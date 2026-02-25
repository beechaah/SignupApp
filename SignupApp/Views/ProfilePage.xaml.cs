using Microsoft.Maui.Controls;

namespace SignupApp.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(string username, string email)
    {
        InitializeComponent();

        UsernameLabel.Text = $"Username: {username}";
        EmailLabel.Text = $"Email: {email}";
    }
}