using TiseRalucaLab7.Models;

namespace TiseRalucaLab7;

public partial class ProductPage : ContentPage
{
    ShopList sl;

    // Constructor modificat sa primeasca lista curenta
    public ProductPage(ShopList slist)
    {
        InitializeComponent();
        sl = slist;
        BindingContext = new Product(); // Pentru Editorul de adaugare produs nou
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var product = (Product)BindingContext;
        await App.Database.SaveProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var product = listView.SelectedItem as Product;
        if (product != null)
        {
            await App.Database.DeleteProductAsync(product);
            listView.ItemsSource = await App.Database.GetProductsAsync();
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    // Aici se face legatura intre Produs si Lista
    async void OnAddButtonClicked(object sender, EventArgs e)
    {
        Product p;
        if (listView.SelectedItem != null)
        {
            p = listView.SelectedItem as Product;
            var lp = new ListProduct()
            {
                ShopListID = sl.ID,
                ProductID = p.ID
            };
            await App.Database.SaveListProductAsync(lp);
            p.ListProducts = new List<ListProduct> { lp };

            // Ne intoarcem la pagina anterioara
            await Navigation.PopAsync();
        }
    }
}