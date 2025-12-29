using Лабораторная_работа_13.Pages.Customers;
using Лабораторная_работа_13.Pages.Products;
using Лабораторная_работа_13.Pages.Orders;

namespace Лабораторная_работа_13
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(CustomersPage), typeof(CustomersPage));
            Routing.RegisterRoute(nameof(OrdersPage), typeof(OrdersPage));
            Routing.RegisterRoute(nameof(ProductsPage), typeof(ProductsPage));
            Routing.RegisterRoute(nameof(CustomersCreatePage), typeof(CustomersCreatePage));
            Routing.RegisterRoute(nameof(ProductsCreatePage), typeof(ProductsCreatePage));
            Routing.RegisterRoute(nameof(OrdersCreatePage), typeof(OrdersCreatePage));
        }
    }
}
