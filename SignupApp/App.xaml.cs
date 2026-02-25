using SignupApp.Views;

namespace SignupApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new SignupPage());
    }
}