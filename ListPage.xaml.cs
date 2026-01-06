using System;
using Postolache_ElenaLab7.Models;

namespace Postolache_ElenaLab7
{
    public partial class ListPage : ContentPage
    {
        public ListPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var items = await App.Database.GetShopsAsync();
            ShopPicker.ItemsSource = (System.Collections.IList)items;
            ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

            var shopl = (ShopList)BindingContext;
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;
            slist.Date = DateTime.UtcNow;

            var selectedShop = ShopPicker.SelectedItem as Shop;
            if (selectedShop != null)
                slist.ShopID = selectedShop.ID;

            await App.Database.SaveShopListAsync(slist);
            await Navigation.PopAsync();
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;
            await App.Database.DeleteShopListAsync(slist);
            await Navigation.PopAsync();
        }

        async void OnChooseButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProductPage((ShopList)this.BindingContext)
            {
                BindingContext = new Product()
            });
        }

        // METODA CERUTA DE SARCINA
        async void OnDeleteItemButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;
            var product = (Product)listView.SelectedItem;

            if (product != null)
            {
                await App.Database.DeleteListProductByIds(slist.ID, product.ID);
                listView.ItemsSource = await App.Database.GetListProductsAsync(slist.ID);
            }
        }
    }
}
