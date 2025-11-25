using TiseRalucaLab7.Models;
namespace TiseRalucaLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        // Obține obiectul ShopList din BindingContext (legat de Editor-ul din XAML)
        var slist = (ShopList)BindingContext;

        // Setează data curentă (UTC) pentru listă
        slist.Date = DateTime.UtcNow;

        // Salvează lista în baza de date
        await App.Database.SaveShopListAsync(slist);

        // Revine la pagina anterioară
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        // Obține obiectul ShopList din BindingContext
        var slist = (ShopList)BindingContext;

        // Șterge lista din baza de date
        await App.Database.DeleteShopListAsync(slist);

        // Revine la pagina anterioară
        await Navigation.PopAsync();
    }
}