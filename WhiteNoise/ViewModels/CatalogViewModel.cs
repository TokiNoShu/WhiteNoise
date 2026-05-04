using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WhiteNoise.Model;

namespace WhiteNoise.ViewModels
{
    class CatalogViewModel : BaseViewModel
    {
        private ModelContext _db;
        private List<Product> _allProducts;

        public ObservableCollection<Category> Categories { get; set; }
        public ObservableCollection<Product> FilteredProducts { get; set; }

        private decimal? _minPrice;
        public decimal? MinPrice
        {
            get => _minPrice;
            set { _minPrice = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private decimal? _maxPrice;
        public decimal? MaxPrice
        {
            get => _maxPrice;
            set { _maxPrice = value; OnPropertyChanged(); ApplyFilters(); }
        }


        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); ApplyFilters(); }
        }




        private bool _is61Keys;
        public bool Is61Keys
        {
            get => _is61Keys;
            set { _is61Keys = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _is76Keys;
        public bool Is76Keys
        {
            get => _is76Keys;
            set { _is76Keys = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _is88Keys;
        public bool Is88Keys
        {
            get => _is88Keys;
            set { _is88Keys = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _is4Strings;
        public bool Is4Strings
        {
            get => _is4Strings;
            set { _is4Strings = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _is5Strings;
        public bool Is5Strings
        {
            get => _is5Strings;
            set { _is5Strings = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _is6Strings;
        public bool Is6Strings
        {
            get => _is6Strings;
            set { _is6Strings = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _is7Strings;
        public bool Is7Strings
        {
            get => _is7Strings;
            set { _is7Strings = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _is12Strings;
        public bool Is12Strings
        {
            get => _is12Strings;
            set { _is12Strings = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string? _selectedBodyShape;
        public string? SelectedBodyShape
        {
            get => _selectedBodyShape;
            set { _selectedBodyShape = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string? _selectedNeckMaterial;
        public string? SelectedNeckMaterial
        {
            get => _selectedNeckMaterial;
            set { _selectedNeckMaterial = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string? _selectedDrumDiameter;
        public string? SelectedDrumDiameter
        {
            get => _selectedDrumDiameter;
            set { _selectedDrumDiameter = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string? _selectedDrumMaterial;
        public string? SelectedDrumMaterial
        {
            get => _selectedDrumMaterial;
            set { _selectedDrumMaterial = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string? _selectedDrumType;
        public string? SelectedDrumType
        {
            get => _selectedDrumType;
            set { _selectedDrumType = value; OnPropertyChanged(); ApplyFilters(); }
        }


        private string? _selectedWindKey;
        public string? SelectedWindKey
        {
            get => _selectedWindKey;
            set { _selectedWindKey = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string? _selectedWindMaterial;
        public string? SelectedWindMaterial
        {
            get => _selectedWindMaterial;
            set { _selectedWindMaterial = value; OnPropertyChanged(); ApplyFilters(); }
        }




        public ObservableCollection<string> BodyShapes { get; set; } = new();
        public ObservableCollection<string> NeckMaterials { get; set; } = new();
        public ObservableCollection<string> DrumDiameters { get; set; } = new();
        public ObservableCollection<string> DrumMaterials { get; set; } = new();
        public ObservableCollection<string> DrumTypes { get; set; } = new();
        public ObservableCollection<string> WindKeys { get; set; } = new();
        public ObservableCollection<string> WindMaterials { get; set; } = new();




        private Visibility _keysFilterVisibility = Visibility.Collapsed;
        public Visibility KeysFilterVisibility
        {
            get => _keysFilterVisibility;
            set { _keysFilterVisibility = value; OnPropertyChanged(); }
        }
        private Visibility _stringsFilterVisibility = Visibility.Collapsed;
        public Visibility StringsFilterVisibility
        {
            get => _stringsFilterVisibility;
            set { _stringsFilterVisibility = value; OnPropertyChanged(); }
        }

        private Visibility _drumFiltersVisibility = Visibility.Collapsed;
        public Visibility DrumFiltersVisibility
        {
            get => _drumFiltersVisibility;
            set { _drumFiltersVisibility = value; OnPropertyChanged(); }
        }

        private Visibility _windFiltersVisibility = Visibility.Collapsed;
        public Visibility WindFiltersVisibility
        {
            get => _windFiltersVisibility;
            set { _windFiltersVisibility = value; OnPropertyChanged(); }
        }



        public ObservableCollection<SortOption> SortOptions { get; }
        private SortOption _selectedSortOption;
        public SortOption SelectedSortOption
        {
            get => _selectedSortOption;
            set { _selectedSortOption = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public ICommand ResetFiltersCommand { get; }
        public ICommand AddToCartCommand { get; }





        private Category _selectedCategory;
        public Category SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); UpdateDynamicFiltersVisibility(); ApplyFilters(); }
        }


        public CatalogViewModel()
        {
            _db = new ModelContext();
            LoadCategories();
            LoadProducts();
            SortOptions = new ObservableCollection<SortOption>
            {
                new SortOption { DisplayName = "По умолчанию", OrderBy = q => q.OrderBy(p => p.ProductId) },
                new SortOption { DisplayName = "Цена (по возрастанию)", OrderBy = q => q.OrderBy(p => p.Price) },
                new SortOption { DisplayName = "Цена (по убыванию)", OrderBy = q => q.OrderByDescending(p => p.Price) },
                new SortOption { DisplayName = "Название (А-Я)", OrderBy = q => q.OrderBy(p => p.Name) },
                new SortOption { DisplayName = "Название (Я-А)", OrderBy = q => q.OrderByDescending(p => p.Name) }
            };
            SelectedSortOption = SortOptions[0];
            ResetFiltersCommand = new RelayCommand(_ => ResetFilters());
            AddToCartCommand = new RelayCommand(AddToCart);
        }

        private void LoadCategories()
        {
            var allCategories = _db.Categories.Include(c => c.ChildCategories).ToList();
            Categories = new ObservableCollection<Category>(allCategories.Where(c => c.ParentCategoryId == null).ToList());
            foreach (var cat in Categories)
            {
                LoadChildCategories(cat, allCategories);
            }
            OnPropertyChanged(nameof(Categories));
        }

        private void LoadChildCategories(Category parent, List<Category> all)
        {
            parent.ChildCategories = all.Where(c => c.ParentCategoryId == parent.CategoryId).ToList();
            foreach (var child in parent.ChildCategories)
                LoadChildCategories(child, all);
        }

        private void LoadProducts()
        {
            _allProducts = _db.Products.Include(p => p.Category)
                                       .Include(p => p.Manufacturer)
                                       .Include(p => p.Warranty)
                                       .ToList();
            ApplyFilters();
        }

        private void UpdateDynamicFiltersVisibility()
        {
            if (SelectedCategory == null)
            {
                KeysFilterVisibility = Visibility.Collapsed;
                StringsFilterVisibility = Visibility.Collapsed;
                DrumFiltersVisibility = Visibility.Collapsed;
                WindFiltersVisibility = Visibility.Collapsed;
                return;
            }

            var rootCategory = GetRootCategory(SelectedCategory);
            switch (rootCategory.Name)
            {
                case "Клавишные":
                    KeysFilterVisibility = Visibility.Visible;
                    StringsFilterVisibility = Visibility.Collapsed;
                    DrumFiltersVisibility = Visibility.Collapsed;
                    WindFiltersVisibility = Visibility.Collapsed;
                    break;
                case "Струнные":
                    KeysFilterVisibility = Visibility.Collapsed;
                    StringsFilterVisibility = Visibility.Visible;
                    DrumFiltersVisibility = Visibility.Collapsed;
                    WindFiltersVisibility = Visibility.Collapsed;
                    break;
                case "Ударные":
                    KeysFilterVisibility = Visibility.Collapsed;
                    StringsFilterVisibility = Visibility.Collapsed;
                    DrumFiltersVisibility = Visibility.Visible;
                    WindFiltersVisibility = Visibility.Collapsed;
                    break;
                case "Духовые":
                    KeysFilterVisibility = Visibility.Collapsed;
                    StringsFilterVisibility = Visibility.Collapsed;
                    DrumFiltersVisibility = Visibility.Collapsed;
                    WindFiltersVisibility = Visibility.Visible;
                    break;
                default:
                    KeysFilterVisibility = Visibility.Collapsed;
                    StringsFilterVisibility = Visibility.Collapsed;
                    DrumFiltersVisibility = Visibility.Collapsed;
                    WindFiltersVisibility = Visibility.Collapsed;
                    break;
            }
        }

        private Category GetRootCategory(Category category)
        {
            while (category.ParentCategory != null)
                category = _db.Categories.FirstOrDefault(c => c.CategoryId == category.ParentCategoryId);
            return category;
        }

        private void ApplyFilters()
        {
            var query = _allProducts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchText))
                query = query.Where(p => p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            if (MinPrice.HasValue)
                query = query.Where(p => p.Price >= MinPrice.Value);
            if (MaxPrice.HasValue)
                query = query.Where(p => p.Price <= MaxPrice.Value);

            if (!string.IsNullOrWhiteSpace(SelectedBodyShape))
                query = query.Where(p => p.BodyShape == SelectedBodyShape);
            if (!string.IsNullOrWhiteSpace(SelectedNeckMaterial))
                query = query.Where(p => p.NeckMaterial == SelectedNeckMaterial);

            if (!string.IsNullOrWhiteSpace(SelectedDrumDiameter))
            {
                if (int.TryParse(SelectedDrumDiameter, out int diam))
                    query = query.Where(p => p.Diameter == diam);
            }

            if (!string.IsNullOrWhiteSpace(SelectedDrumMaterial))
                query = query.Where(p => p.DrumMaterial == SelectedDrumMaterial);
            if (!string.IsNullOrWhiteSpace(SelectedDrumType))
                query = query.Where(p => p.DrumType == SelectedDrumType);

            if (!string.IsNullOrWhiteSpace(SelectedWindKey))
                query = query.Where(p => p.WindKey == SelectedWindKey);
            if (!string.IsNullOrWhiteSpace(SelectedWindMaterial))
                query = query.Where(p => p.WindMaterial == SelectedWindMaterial);

            if (SelectedCategory != null)
            {
                var categoryIds = GetCategoryAndSubIds(SelectedCategory.CategoryId);
                query = query.Where(p => categoryIds.Contains(p.CategoryId));
            }

            var selectedKeys = new List<int>();
            if (Is61Keys) selectedKeys.Add(61);
            if (Is76Keys) selectedKeys.Add(76);
            if (Is88Keys) selectedKeys.Add(88);
            if (selectedKeys.Any())
                query = query.Where(p => selectedKeys.Contains(p.KeysCount ?? 0));

            var selectedStrings = new List<int>();
            if (Is4Strings) selectedStrings.Add(4);
            if (Is5Strings) selectedStrings.Add(5);
            if (Is6Strings) selectedStrings.Add(6);
            if (Is7Strings) selectedStrings.Add(7);
            if (Is12Strings) selectedStrings.Add(12);
            if (selectedStrings.Any())
                query = query.Where(p => selectedStrings.Contains(p.StringsCount ?? 0));


            if (SelectedSortOption?.OrderBy != null)
                query = SelectedSortOption.OrderBy(query);
            else
                query = query.OrderBy(p => p.ProductId);


            FilteredProducts = new ObservableCollection<Product>(query.ToList());
            OnPropertyChanged(nameof(FilteredProducts));

        }
        private List<int> GetCategoryAndSubIds(int categoryId)
        {
            var ids = new List<int> { categoryId };
            var children = _db.Categories.Where(c => c.ParentCategoryId == categoryId).ToList();
            foreach (var child in children)
                ids.AddRange(GetCategoryAndSubIds(child.CategoryId));
            return ids;
        }

        private void ResetFilters()
        {
            MinPrice = null;
            MaxPrice = null;
            SearchText = "";
            Is61Keys = false; Is76Keys = false; Is88Keys = false;
            Is4Strings = false; Is5Strings = false; Is6Strings = false; Is7Strings = false; Is12Strings = false;
            SelectedCategory = null;
            SelectedBodyShape = null;
            SelectedNeckMaterial = null;
            SelectedDrumDiameter = null;
            SelectedDrumMaterial = null;
            SelectedDrumType = null;
            SelectedWindKey = null;
            SelectedWindMaterial = null;
        }

        private void AddToCart(object parameter)
        {
            var product = parameter as Product;
            if (product == null) return;
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Для добавления в корзину нужно войти.", "Авторизация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                using(var db = new ModelContext())
                {
                    var cart = db.Carts.FirstOrDefault(c => c.UserId == Session.CurrentUser.UserId);
                    if(cart == null)
                    {
                        cart = new Cart
                        {
                            UserId = Session.CurrentUser.UserId,
                            CreatedAt = DateTime.Now
                        };
                        db.Carts.Add(cart);
                        db.SaveChanges();
                    }

                    var cartItem = db.CartItems.FirstOrDefault(ci => ci.CartId == cart.CartId && ci.ProductId == product.ProductId);
                    if(cartItem == null)
                    {
                        cartItem = new CartItem
                        {
                            CartId = cart.CartId,
                            ProductId = product.ProductId,
                            Quantity = 1
                        };
                        db.CartItems.Add(cartItem);
                    }
                    else
                    {
                        cartItem.Quantity++;
                    }

                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении в корзину: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadFilterOptions()
        {
            BodyShapes.Clear();
            NeckMaterials.Clear();
            DrumDiameters.Clear();
            DrumMaterials.Clear();
            DrumTypes.Clear();
            WindKeys.Clear();
            WindMaterials.Clear();

            foreach (var p in _allProducts)
            {
                if (!string.IsNullOrEmpty(p.BodyShape) && !BodyShapes.Contains(p.BodyShape))
                    BodyShapes.Add(p.BodyShape);
                if (!string.IsNullOrEmpty(p.NeckMaterial) && !NeckMaterials.Contains(p.NeckMaterial))
                    NeckMaterials.Add(p.NeckMaterial);
                if (p.Diameter.HasValue && !DrumDiameters.Contains(p.Diameter.Value.ToString()))
                    DrumDiameters.Add(p.Diameter.Value.ToString());
                if (!string.IsNullOrEmpty(p.DrumMaterial) && !DrumMaterials.Contains(p.DrumMaterial))
                    DrumMaterials.Add(p.DrumMaterial);
                if (!string.IsNullOrEmpty(p.DrumType) && !DrumTypes.Contains(p.DrumType))
                    DrumTypes.Add(p.DrumType);
                if (!string.IsNullOrEmpty(p.WindKey) && !WindKeys.Contains(p.WindKey))
                    WindKeys.Add(p.WindKey);
                if (!string.IsNullOrEmpty(p.WindMaterial) && !WindMaterials.Contains(p.WindMaterial))
                    WindMaterials.Add(p.WindMaterial);
            }

            OnPropertyChanged(nameof(BodyShapes));
            OnPropertyChanged(nameof(NeckMaterials));
            OnPropertyChanged(nameof(DrumDiameters));
            OnPropertyChanged(nameof(DrumMaterials));
            OnPropertyChanged(nameof(DrumTypes));
            OnPropertyChanged(nameof(WindKeys));
            OnPropertyChanged(nameof(WindMaterials));
        }
    }

}
