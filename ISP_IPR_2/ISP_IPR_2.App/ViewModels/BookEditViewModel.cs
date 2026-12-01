//using Android.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ISP_IPR_2.Application.Books.Commands;
using ISP_IPR_2.Domain;
using MediatR;
using System.Net;
//using static Android.Icu.Text.CaseMap;

namespace ISP_IPR_2.App.ViewModels;

[QueryProperty(nameof(BookId), "BookId")]
[QueryProperty(nameof(AuthorId), "AuthorId")]
public partial class BookEditViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    [ObservableProperty]
    private int _bookId;

    [ObservableProperty]
    private int _authorId;

    [ObservableProperty]
    private string _title = "";

    [ObservableProperty]
    private double _rating;

    [ObservableProperty]
    private int _pages;

    [ObservableProperty]
    private int _publishedYear;

    [ObservableProperty]
    private string _genre = "";

    [ObservableProperty]
    private string _statusMessage = "";

    public BookEditViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [RelayCommand]
    private async Task SaveBookAsync()
    {
        var book = new Book
        {
            Id = BookId,
            Title = Title,
            Rating = Rating,
            Pages = Pages,
            PublishedYear = PublishedYear,
            Genre = Genre,
            AuthorId = AuthorId
        };

        var resultId = await _mediator.Send(new CreateOrUpdateBookCommand(book));
        StatusMessage = BookId == 0 ? $"Книга создана (Id={resultId})" : "Книга обновлена";
    }
}