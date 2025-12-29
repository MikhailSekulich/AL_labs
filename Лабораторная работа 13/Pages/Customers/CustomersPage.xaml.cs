namespace Лабораторная_работа_13;

using Data.Models;
using Лабораторная_работа_13.Pages.Customers;

public partial class CustomersPage : ContentPage
{
	private readonly DataContext _context;
	public CustomersPage(DataContext context)
	{
		InitializeComponent();
		_context = context;
	}

    private async void CustomersCreateBtn_Clicked(object sender, EventArgs e)
    {
		await Shell.Current.GoToAsync(nameof(CustomersCreatePage));
    }
}