using System.Threading.Tasks;

namespace Лабораторная_работа_13
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void CustomersBtn_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(CustomersPage));
        }

        private async void ProductsBtn_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ProductsPage));
        }

        private async void OrdersBtn_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(OrdersPage));
        }
    }
}
