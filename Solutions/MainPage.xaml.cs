using Firebase.Database;

namespace Solutions
{
    public partial class MainPage : ContentPage
    {
        private readonly FirebaseClient _firebaseClient;
        

        public MainPage()
        {
            InitializeComponent();

            _firebaseClient = new FirebaseClient("https://solutions-1a031-default-rtdb.firebaseio.com/");

        }

        private async void SignInButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignInPage());
        }

    }
}
