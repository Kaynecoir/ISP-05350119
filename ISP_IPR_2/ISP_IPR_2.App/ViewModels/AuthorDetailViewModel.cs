using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ISP_IPR_2.Application.Authors.Commands;
using ISP_IPR_2.Application.Authors.Queries;
using ISP_IPR_2.Application.Books.Commands;
using ISP_IPR_2.Domain;
using MediatR;
using System.Collections.ObjectModel;

namespace ISP_IPR_2.App.ViewModels;

[QueryProperty(nameof(AuthorId), "AuthorId")]
public partial class AuthorDetailViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    [ObservableProperty]
    private int _authorId;

    [ObservableProperty]
    private Author? _author;

    [ObservableProperty]
    private ObservableCollection<Book> _books = [];

    [ObservableProperty]
    private string _statusMessage = "";

    public AuthorDetailViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    partial void OnAuthorIdChanged(int value)
    {
        if (value > 0)
            _ = LoadAuthorAsync();
    }

    [RelayCommand]
    private async Task LoadAuthorAsync()
    {
        StatusMessage = "Загрузка...";
        Author = await _mediator.Send(new GetAuthorDetailsQuery(AuthorId));
        Books = new ObservableCollection<Book>(Author?.Books ?? []);
        StatusMessage = Author != null ? $"Книг: {Books.Count}" : "Автор не найден";
    }

    [RelayCommand]
    private async Task DeleteBookAsync(Book? book)
    {
        if (book == null) return;

        var result = await _mediator.Send(new DeleteBookCommand(book.Id));
        if (result)
        {
            Books.Remove(book);
            StatusMessage = "Книга удалена";
        }
    }

    [RelayCommand]
    private async Task DeleteAuthorAsync()
    {
        var result = await _mediator.Send(new DeleteAuthorCommand(AuthorId));
        if (result)
        {
            StatusMessage = "Автор удалён";
            // Здесь можно вернуться назад через Shell.Current.GoToAsync("..")
        }
    }
}