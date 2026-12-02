using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ISP_IPR_2.Application.Authors.Commands;
using ISP_IPR_2.Application.Authors.Queries;
using ISP_IPR_2.Domain;
using MediatR;

namespace ISP_IPR_2.App.ViewModels;

[QueryProperty(nameof(AuthorId), "AuthorId")]
public partial class AuthorEditViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    [ObservableProperty]
    private int _authorId;

    [ObservableProperty]
    private string _fullName = "";

    [ObservableProperty]
    private DateTime? _birthDate;

    [ObservableProperty]
    private string _photoFileName = "";

    [ObservableProperty]
    private string _statusMessage = "";

    public AuthorEditViewModel(IMediator mediator)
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
        var author = await _mediator.Send(new GetAuthorDetailsQuery(AuthorId));
        if (author != null)
        {
            FullName = author.FullName;
            BirthDate = author.BirthDate;
            PhotoFileName = author.PhotoFileName ?? "";
        }
    }

    [RelayCommand]
    private async Task SaveAuthorAsync()
    {
        var author = new Author
        {
            Id = AuthorId,
            FullName = FullName,
            BirthDate = BirthDate,
            PhotoFileName = string.IsNullOrEmpty(PhotoFileName) ? null : PhotoFileName
        };

        var resultId = await _mediator.Send(new CreateOrUpdateAuthorCommand(author));
        StatusMessage = AuthorId == 0 ? $"Автор создан (Id={resultId})" : "Автор обновлён";
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Выберите фото автора",
            FileTypes = FilePickerFileType.Images
        });

        if (result != null)
        {
            // Копируем файл в AppDataDirectory с именем = Id (или временным именем, если Id=0)
            var fileName = AuthorId > 0 ? $"{AuthorId}.png" : $"temp_{Guid.NewGuid()}.png";
            var destPath = Path.Combine(FileSystem.AppDataDirectory, "Authors", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
            File.Copy(result.FullPath, destPath, overwrite: true);
            PhotoFileName = fileName;
            StatusMessage = "Фото сохранено";
        }
    }
}