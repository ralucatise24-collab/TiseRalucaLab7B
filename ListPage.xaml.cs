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
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });


    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        var product = listView.SelectedItem as Product;
        if (product != null)
        {
            // Ștergem legătura produsului din lista curentă
            var shopl = (ShopList)BindingContext;

            var lp = new ListProduct()
            {
                ShopListID = shopl.ID,
                ProductID = product.ID
            };

            // Ștergem produsul din baza de date
            await App.Database.DeleteProductAsync(product);

            // Reîncărcăm lista de produse pentru lista curentă
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
    }
}