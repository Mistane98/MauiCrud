namespace CRUD
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }


        private void OnButtonClicked(object sender, EventArgs e)
        {
            DisplayAlert("Bravo 🎉", "Ton app MAUI fonctionne !", "OK");
        }


    }

}
