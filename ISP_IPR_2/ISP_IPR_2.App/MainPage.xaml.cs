using ISP_IPR_2.App.ViewModels;
using ISP_IPR_2.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace ISP_IPR_2.App;

public partial class MainPage : ContentPage
{
    private readonly AuthorListViewModel _viewModel;

    public MainPage(AuthorListViewModel viewModel)
    {
        _viewModel = viewModel;
        BindingContext = _viewModel;
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAuthorsCommand.ExecuteAsync(null);
    }

    private async void OnBookClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Book book)
        {
            var parameters = new Dictionary<string, object>
            {
                { "BookId", book.Id },
                { "AuthorId", book.AuthorId }
            };
            await Shell.Current.GoToAsync(nameof(BookEditPage), parameters);
        }
    }

    private async void OnAddBookClicked(object? sender, EventArgs e)
    {
        if (_viewModel.SelectedAuthor == null)
        {
            await DisplayAlert("Ошибка", "Сначала выберите автора", "OK");
            return;
        }
        var parameters = new Dictionary<string, object>
        {
            { "BookId", 0 },
            { "AuthorId", _viewModel.SelectedAuthor.Id }
        };
        await Shell.Current.GoToAsync(nameof(BookEditPage), parameters);
    }

    private async void OnEditAuthorClicked(object? sender, EventArgs e)
    {
        if (_viewModel.SelectedAuthor == null)
        {
            await DisplayAlert("Ошибка", "Сначала выберите автора", "OK");
            return;
        }
        var parameters = new Dictionary<string, object> { { "AuthorId", _viewModel.SelectedAuthor.Id } };
        await Shell.Current.GoToAsync(nameof(AuthorEditPage), parameters);
    }

    private async void OnAddAuthorClicked(object? sender, EventArgs e)
    {
        var parameters = new Dictionary<string, object> { { "AuthorId", 0 } };
        await Shell.Current.GoToAsync(nameof(AuthorEditPage), parameters);
    }
}