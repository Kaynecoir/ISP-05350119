using ISP_IPR_2.App.ViewModels;
using ISP_IPR_2.Domain;

namespace ISP_IPR_2.App;

public partial class AuthorDetailPage : ContentPage
{
    private readonly AuthorDetailViewModel _viewModel;

    public AuthorDetailPage(AuthorDetailViewModel viewModel)
    {
        _viewModel = viewModel;
        BindingContext = _viewModel;
        InitializeComponent();
    }

    private async void OnEditBookClicked(object? sender, EventArgs e)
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

    private async void OnDeleteBookClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Book book)
        {
            var confirm = await DisplayAlert("Подтверждение", $"Удалить книгу '{book.Title}'?", "Да", "Нет");
            if (confirm)
                await _viewModel.DeleteBookCommand.ExecuteAsync(book);
        }
    }

    private async void OnAddBookClicked(object? sender, EventArgs e)
    {
        var parameters = new Dictionary<string, object>
        {
            { "BookId", 0 },
            { "AuthorId", _viewModel.AuthorId }
        };
        await Shell.Current.GoToAsync(nameof(BookEditPage), parameters);
    }

    private async void OnDeleteAuthorClicked(object? sender, EventArgs e)
    {
        var confirm = await DisplayAlert("Подтверждение", "Удалить автора и все его книги?", "Да", "Нет");
        if (confirm)
        {
            await _viewModel.DeleteAuthorCommand.ExecuteAsync(null);
            await Shell.Current.GoToAsync("..");
        }
    }
}