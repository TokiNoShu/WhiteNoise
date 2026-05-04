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
    public class UsersAdminViewModel : BaseViewModel
    {
        private ModelContext _db;
        public ObservableCollection<User> Users { get; set; }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public UsersAdminViewModel()
        {
            _db = new ModelContext();
            LoadUsers();
            AddCommand = new RelayCommand(_ => AddUser());
            EditCommand = new RelayCommand(EditUser, CanEditDelete);
            DeleteCommand = new RelayCommand(DeleteUser, CanEditDelete);
        }

        private void LoadUsers()
        {
            Users = new ObservableCollection<User>(_db.Users.ToList());
            OnPropertyChanged(nameof(Users));
        }

        private void AddUser()
        {
            var dialog = new UserEditDialog();
            if(dialog.ShowDialog() == true)
            {
                _db.Users.Add(dialog.NewUser);
                _db.SaveChanges();
                LoadUsers();
            }
        }

        private void EditUser(object parameter)
        {
            var user = parameter as User;
            if (user == null) return;
            var dialog = new UserEditDialog(user);
            if(dialog.ShowDialog() == true)
            {
                _db.SaveChanges();
                LoadUsers();
            }
        }

        private void DeleteUser(object parameter)
        {
            var user = parameter as User;
            if(user == null) return;
            if(MessageBox.Show($"Удалить пользователя {user.Login}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new ModelContext())
                {
                    var userToDelete = db.Users
                        .Include(u => u.Cart)
                            .ThenInclude(c => c.CartItems)
                        .Include(u => u.Wishlist)
                            .ThenInclude(w => w.WishlistItems)
                        .Include(u => u.Reviews)
                        .Include(u => u.Orders)
                        .FirstOrDefault(u => u.UserId == user.UserId);

                    if (userToDelete == null) return;

                    if (userToDelete.Cart != null)
                    {
                        db.CartItems.RemoveRange(userToDelete.Cart.CartItems);
                        db.Carts.Remove(userToDelete.Cart);
                    }

                    if (userToDelete.Wishlist != null)
                    {
                        db.WishlistItems.RemoveRange(userToDelete.Wishlist.WishlistItems);
                        db.Wishlists.Remove(userToDelete.Wishlist);
                    }

                    if (userToDelete.Reviews.Any())
                    {
                        foreach (var review in userToDelete.Reviews) review.UserId = null;
                    }

                    foreach (var order in userToDelete.Orders)
                    {
                        order.UserId = null;
                    }

                    db.Users.Remove(userToDelete);
                    db.SaveChanges();
                }
                LoadUsers();
            }
        }
        private bool CanEditDelete(object arg) => arg is User;
    }
}
