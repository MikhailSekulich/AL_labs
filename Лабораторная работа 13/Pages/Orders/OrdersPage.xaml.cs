namespace Лабораторная_работа_13;

using Лабораторная_работа_13.Pages.Orders;

public partial class OrdersPage : ContentPage
{
	public OrdersPage()
	{
		InitializeComponent();
	}

    private async void OrdersCreateBtn_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OrdersCreatePage));
    }
}