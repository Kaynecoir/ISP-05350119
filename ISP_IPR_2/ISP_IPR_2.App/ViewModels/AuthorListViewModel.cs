using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ISP_IPR_2.Application.Authors.Queries;
using ISP_IPR_2.Domain;
using MediatR;

namespace ISP_IPR_2.App.ViewModels;

public partial class AuthorListViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    [ObservableProperty]
    private ObservableCollection<Author> _authors = [];

    [ObservableProperty]
    private Author? _selectedAuthor;

    [ObservableProperty]
    private ObservableCollection<Book> _books = [];

    [ObservableProperty]
    private string _statusMessage = "Загрузка...";

    public AuthorListViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [RelayCommand]
    private async Task LoadAuthorsAsync()
    {
        StatusMessage = "Загрузка авторов...";
        var authors = await _mediator.Send(new GetAuthorsListQuery());
        Authors = new ObservableCollection<Author>(authors);
        StatusMessage = $"Загружено авторов: {Authors.Count}";
    }

    partial void OnSelectedAuthorChanged(Author? value)
    {
        if (value != null)
            _ = LoadAuthorDetailsAsync(value.Id);
    }

    [RelayCommand]
    private async Task LoadAuthorDetailsAsync(int authorId)
    {
        StatusMessage = "Загрузка книг...";
        var author = await _mediator.Send(new GetAuthorDetailsQuery(authorId));
        Books = new ObservableCollection<Book>(author?.Books ?? []);
        StatusMessage = $"Книг: {Books.Count}";
    }
}