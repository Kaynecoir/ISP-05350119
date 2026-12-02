using ISP_IPR_2.App.ViewModels;

namespace ISP_IPR_2.App;

public partial class AuthorEditPage : ContentPage
{
    public AuthorEditPage(AuthorEditViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }
}