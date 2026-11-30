using System.Text.Json;

namespace ISP_IPR_1.Services;

public class RateService(HttpClient http) : IRateService
{
    private static readonly string[] Codes = ["RUB", "EUR", "USD", "CHF", "CNY", "GBP"];

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public IEnumerable<Rate> GetRates(DateTime date) =>
        GetRatesAsync(date).GetAwaiter().GetResult();

    private async Task<List<Rate>> GetRatesAsync(DateTime date)
    {
        string url = $"exrates/rates?periodicity=0&date={date:yyyy-MM-dd}";
        string json = await http.GetStringAsync(url);

        var all = JsonSerializer.Deserialize<List<Rate>>(json, JsonOptions) ?? [];

        return all.Where(r => Codes.Contains(r.Cur_Abbreviation ?? ""))
                  .OrderBy(r => Array.IndexOf(Codes, r.Cur_Abbreviation))
                  .ToList();
    }
}