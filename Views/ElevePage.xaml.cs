using CRUD.ViewModels;



namespace CRUDApp.Views;

public partial class ElevePage : ContentPage
{
    public ElevePage(EleveViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
