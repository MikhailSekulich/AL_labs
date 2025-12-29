namespace Лабораторная_работа_13;

using Лабораторная_работа_13.Pages.Products;

public partial class ProductsPage : ContentPage
{
	public ProductsPage()
	{
		InitializeComponent();
	}

    private async void ProductsCreateBtn_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ProductsCreatePage));
    }
}