namespace ISP_IPR_2.App;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(AuthorDetailPage), typeof(AuthorDetailPage));
        Routing.RegisterRoute(nameof(BookEditPage), typeof(BookEditPage));
        Routing.RegisterRoute(nameof(AuthorEditPage), typeof(AuthorEditPage));
    }
}
