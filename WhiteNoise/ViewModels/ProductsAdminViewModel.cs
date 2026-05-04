using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WhiteNoise.Model;
using WhiteNoise.View.Windows;

namespace WhiteNoise.ViewModels
{
    public class ProductsAdminViewModel : BaseViewModel
    {
        public ModelContext _db;
        public ObservableCollection<Product> Products { get; set; }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public ProductsAdminViewModel()
        {
            _db = new ModelContext();
            LoadProducts();
            AddCommand = new RelayCommand(_ => AddProduct());
            EditCommand = new RelayCommand(EditProduct, CanEditDelete);
            DeleteCommand = new RelayCommand(DeleteProduct, CanEditDelete);
        }

        private void LoadProducts()
        {
            Products = new ObservableCollection<Product>(_db.Products.Include(p => p.Category)
                                                                     .Include(p => p.Manufacturer)
                                                                     .ToList());
            OnPropertyChanged(nameof(Products));
        }

        private void AddProduct()
        {
            var dialog = new ProductEditDialog();
            if(dialog.ShowDialog() == true)
            {
                _db.Products.Add(dialog.NewProduct);
                _db.SaveChanges();
                LoadProducts();
            }
        }

        private void EditProduct(object parameter)
        {
            var product = parameter as Product;
            if (product == null) return;
            var dialog = new ProductEditDialog(product);
            if (dialog.ShowDialog() == true)
            {
                _db.SaveChanges();
                LoadProducts();
            }
        }

        private void DeleteProduct(object parameter)
        {
            var product = parameter as Product;
            if (product == null) return;
            if (MessageBox.Show($"Удалить товар {product.Name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new ModelContext())
                {
                    var productToDelete = db.Products.Include(p => p.CartItems)
                                                     .Include(p => p.WishlistItems)
                                                     .Include(p => p.Reviews)
                                                     .FirstOrDefault(p => p.ProductId == product.ProductId);

                    if (productToDelete == null) return;
                    if (productToDelete.CartItems.Any())
                        db.CartItems.RemoveRange(productToDelete.CartItems);

                    if (productToDelete.WishlistItems.Any())
                        db.WishlistItems.RemoveRange(productToDelete.WishlistItems);

                    if (productToDelete.Reviews.Any())
                        db.Reviews.RemoveRange(productToDelete.Reviews);
                    db.Products.Remove(productToDelete);
                    _db.SaveChanges();
                }
                LoadProducts();
            }
        }

        private bool CanEditDelete(object arg) => arg is Product;
    }
}
