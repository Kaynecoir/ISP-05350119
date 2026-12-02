using ISP_IPR_2.App.ViewModels;

namespace ISP_IPR_2.App;

public partial class BookEditPage : ContentPage
{
    public BookEditPage(BookEditViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }
}