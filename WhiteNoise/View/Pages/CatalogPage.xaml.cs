using System.Windows;
using System.Windows.Controls;
using WhiteNoise.Model;
using WhiteNoise.ViewModels;

namespace WhiteNoise.View.Pages
{
    public partial class CatalogPage : Page
    {
        private CatalogViewModel _viewModel;
        public CatalogPage()
        {
            InitializeComponent();
            _viewModel = new CatalogViewModel();
            DataContext = _viewModel;
        }
        private void CategoriesTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is Category selectedCat)
                _viewModel.SelectedCategory = selectedCat;
        }
    }
}
