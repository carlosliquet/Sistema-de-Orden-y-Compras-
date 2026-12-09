namespace Solutions;
using System.Text.RegularExpressions;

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

        // NAME VALIDATION
        if (string.IsNullOrWhiteSpace(Entry_name.Text))
        {
            Error_Message.Text = "Please enter your name.";
            Error_Message.IsVisible = true;
            return;
        }

        // Maximum 11 characters (strictly less than 12)
       

        // Letters and spaces only
        if (!Regex.IsMatch(Entry_name.Text, @"^[\p{L} ]+$"))
        {
            Error_Message.Text = "Your name cannot contain numbers or symbols.";
            Error_Message.IsVisible = true;
            return;
        }


        // PHONE VALIDATION
        if (!string.IsNullOrWhiteSpace(Entry_phone.Text))
        {
            if (!Regex.IsMatch(Entry_phone.Text, @"^[0-9+\-() ]+$"))
            {
                Error_Message.Text = "Phone number can only contain numbers and phone symbols.";
                Error_Message.IsVisible = true;
                return;
            }
        }


        // USERNAME VALIDATION
        if (string.IsNullOrWhiteSpace(Entry_username.Text))
        {
            Error_Message.Text = "Please enter your username.";
            Error_Message.IsVisible = true;
            return;
        }


        // PASSWORD VALIDATION
        if (string.IsNullOrWhiteSpace(Entry_password.Text))
        {
            Error_Message.Text = "Please enter your password.";
            Error_Message.IsVisible = true;
            return;
        }

        // Minimum 8 characters
        if (Entry_password.Text.Length < 8)
        {
            Error_Message.Text = "Password must contain at least 8 characters.";
            Error_Message.IsVisible = true;
            return;
        }

        // At least one number
        if (!Regex.IsMatch(Entry_password.Text, @"[0-9]"))
        {
            Error_Message.Text = "Password must contain at least one number.";
            Error_Message.IsVisible = true;
            return;
        }

        // At least one special symbol
        if (!Regex.IsMatch(Entry_password.Text, @"[^a-zA-Z0-9]"))
        {
            Error_Message.Text = "Password must contain at least one special symbol.";
            Error_Message.IsVisible = true;
            return;
        }


        // ADDRESS VALIDATION
        if (!string.IsNullOrWhiteSpace(Entry_address.Text))
        {
            if (!Regex.IsMatch(Entry_address.Text, @"^[\p{L}0-9 ]+$"))
            {
                Error_Message.Text = "Address can only contain letters and numbers.";
                Error_Message.IsVisible = true;
                return;
            }
        }


        // SUCCESS
        DisplayAlert(
            "Registration",
            "All information has been validated successfully!",
            "OK");
    }
}