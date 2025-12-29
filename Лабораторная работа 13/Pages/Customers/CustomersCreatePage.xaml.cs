using Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Controls;
namespace Лабораторная_работа_13.Pages.Customers;

public partial class CustomersCreatePage : ContentPage
{
	private readonly DataContext _context;
	public CustomersCreatePage(DataContext context)
	{
		InitializeComponent();
		_context = context;
	}

    private async void CustomersCreateSubmintBtn_Clicked(object sender, EventArgs e)
    {
		await _context.Customer.AddAsync(new Customer {
			FirstName = CustomersCreateFirstNameEntry.Text,
			LastName = CustomersCreateLastNameEntry.Text,
			MiddleName = CustomersCreateMiddleNameEntry.Text
		});
		await _context.SaveChangesAsync();
    }
}