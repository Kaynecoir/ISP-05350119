using System.Globalization;
using ISP_IPR_1.Services;

namespace ISP_IPR_1;

public partial class MainPage : ContentPage
{
    private readonly IRateService _rateService;   
    private List<Rate> _rates = [];
    private bool _suppress;                      
    private bool _loading;

    public MainPage(IRateService rateService)
    {
        _rateService = rateService;
        InitializeComponent();                   
        _ = LoadAsync(DateTime.Today);
    }

    private Rate? Current => curPicker.SelectedItem as Rate;

    private async Task LoadAsync(DateTime date)
    {
        if (_loading) return;
        _loading = true;
        int? savedId = Current?.Cur_ID;

        try
        {
            statusLabel.Text = "Загрузка курсов…";

            _rates = (await Task.Run(() => _rateService.GetRates(date))).ToList();

            ratesList.ItemsSource = _rates;
            curPicker.ItemsSource = _rates;
            curPicker.SelectedItem =
                _rates.FirstOrDefault(r => r.Cur_ID == savedId) ?? _rates.FirstOrDefault();

            statusLabel.Text = _rates.Count == 0
                ? $"Курсы на {date:dd.MM.yyyy} не найдены"
                : $"Курсы НБ РБ на {date:dd.MM.yyyy} · валют: {_rates.Count}";

            ShowRate();
            RecalcFromByn();
        }
        catch (HttpRequestException ex)
        {
            statusLabel.Text = "Нет связи с НБРБ: " + ex.Message;
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Ошибка: " + ex.Message;
        }
        finally
        {
            _loading = false;
        }
    }

    private void OnDateSelected(object? sender, DateChangedEventArgs e) => _ = LoadAsync(DateTime.Today);

    private async void OnReloadClicked(object? sender, EventArgs e) => await LoadAsync(DateTime.Today);

    private void OnCurrencyChanged(object? sender, EventArgs e)
    {
        ShowRate();
        RecalcFromByn();
    }

    private void ShowRate()
    {
        if (Current is not Rate r)
        {
            rateLabel.Text = "";
            curHeader.Text = "—";
            return;
        }

        curHeader.Text = r.Cur_Abbreviation;
        rateLabel.Text =
            $"1 {r.Cur_Abbreviation} = {r.BynPerUnit.ToString("F6", CultureInfo.CurrentCulture)} BYN"
            + (r.Cur_Scale != 1 ? $"   (в бюллетене: {r.Cur_Scale} {r.Cur_Abbreviation})" : "");
    }

    private void OnBynChanged(object? sender, TextChangedEventArgs e)
    {
        if (_suppress) return;
        RecalcFromByn();
    }

    private void OnForChanged(object? sender, TextChangedEventArgs e)
    {
        if (_suppress) return;
        RecalcFromForeign();
    }

    private void RecalcFromByn()
    {
        if (Current is not Rate r || r.BynPerUnit <= 0) return;

        if (!TryRead(bynEntry.Text, out double byn))
        {
            SetText(forEntry, "");
            return;
        }
        SetText(forEntry, (byn / r.BynPerUnit).ToString("F4", CultureInfo.CurrentCulture));
    }

    private void RecalcFromForeign()
    {
        if (Current is not Rate r || r.BynPerUnit <= 0) return;

        if (!TryRead(forEntry.Text, out double amount))
        {
            SetText(bynEntry, "");
            return;
        }
        SetText(bynEntry, (amount * r.BynPerUnit).ToString("F4", CultureInfo.CurrentCulture));
    }

    private void SetText(Entry entry, string text)
    {
        _suppress = true;
        try { entry.Text = text; }
        finally { _suppress = false; }
    }

    private void OnResetClicked(object? sender, EventArgs e)
    {
        _suppress = true;
        try { bynEntry.Text = forEntry.Text = ""; }
        finally { _suppress = false; }
    }

    private static bool TryRead(string? text, out double value)
    {
        text = text?.Replace(',', '.').Trim();
        return double.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value)
               && value >= 0 && !double.IsInfinity(value);
    }
}