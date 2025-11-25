using TiseRalucaLab7.Models;
namespace TiseRalucaLab7;

public partial class ListEntryPage : ContentPage
{
	public ListEntryPage()
	{
		InitializeComponent();
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Populeaz? ListView cu datele din baza de date
        listView.ItemsSource = await App.Database.GetShopListsAsync();
    }

    async void OnShopListAddedClicked(object sender, EventArgs e)
    {
        // Navigheaz? c?tre pagina ListPage cu un obiect nou ShopList
        await Navigation.PushAsync(new ListPage
        {
            BindingContext = new ShopList()
        });
    }

    async void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        {
            // Navigheaz? c?tre pagina ListPage cu obiectul selectat
            await Navigation.PushAsync(new ListPage
            {
                BindingContext = e.SelectedItem as ShopList
            });
        }
    }
}