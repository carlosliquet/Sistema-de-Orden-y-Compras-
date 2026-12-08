namespace Solutions;

public partial class SignInPage : ContentPage
{
    public SignInPage()
    {
        InitializeComponent();
    }

    private async void BackPageButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void CreateUser_Clicked(object sender, EventArgs e)
    {
        Error_Message.IsVisible = false;
        Error_Message.Text = "";

        if (string.IsNullOrWhiteSpace(Entry_name.Text))
        {
            Error_Message.Text = "Please enter your name.";
            Error_Message.IsVisible = true;
            return;
        }

        if (Entry_name.Text.Length > 12)
        {
            Error_Message.Text = "Maximum 12 characters allowed.";
            Error_Message.IsVisible = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(Entry_username.Text))
        {
            Error_Message.Text = "Please enter your username.";
            Error_Message.IsVisible = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(Entry_password.Text))
        {
            Error_Message.Text = "Please enter your password.";
            Error_Message.IsVisible = true;
            return;
        }
    }
}