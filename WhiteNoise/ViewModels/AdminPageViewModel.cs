namespace WhiteNoise.ViewModels
{
    public class AdminPageViewModel : BaseViewModel
    {
        public UsersAdminViewModel UsersVM { get; }
        public ProductsAdminViewModel ProductsVM { get; }
        public OrdersAdminViewModel OrdersVM { get; }

        public AdminPageViewModel()
        {
            UsersVM = new UsersAdminViewModel();
            ProductsVM = new ProductsAdminViewModel();
            OrdersVM = new OrdersAdminViewModel();
        }

    }
}
