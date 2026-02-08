using Aquila.ApiStarter.Maui;

namespace ApiStarter.SampleApp
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
            LoadProfile();
        }

        private async void LoadProfile()
        {
            var api =   AqlStarter.Create("https://jsonplaceholder.typicode.com");

            var result = await api.GetAsync<User>("/users/1");

            if (result.Ok)
            {
                DisplayAlert("Success", result.Data!.Name, "OK");
            }
            else
            {
                DisplayAlert("Error", result.Message, "OK");
            }
        }

    }
    public class User
    {
        public string Name { get; set; } = "";
    }
}
