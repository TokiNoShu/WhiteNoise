using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using WhiteNoise.Core;
using WhiteNoise.Model;

namespace WhiteNoise.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditDialog.xaml
    /// </summary>
    public partial class ProductEditDialog : Window
    {
        private ModelContext _db;
        private Product? _editingProduct;
        public Product? NewProduct { get; private set; }
        private bool IsEditMode => _editingProduct != null;
        private string _selectedImagePath;

        public List<Category> Categories { get; private set; }
        public List<Manufacturer> Manufacturers { get; private set; }

        public ProductEditDialog(Product? product = null)
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            _db = new ModelContext();
            _editingProduct = product;

            Categories = _db.Categories.ToList();
            Manufacturers = _db.Manufacturers.ToList();

            CategoryCombo.ItemsSource = Categories;
            ManufacturerCombo.ItemsSource = Manufacturers;

            CategoryCombo.SelectionChanged += CategoryCombo_SelectionChanged;

            if (IsEditMode && _editingProduct != null)
            {
                TitleTextBlock.Text = "Редактирование товара";
                LoadProductData();
            }
            else TitleTextBlock.Text = "Добавление товара";
        }

        private void LoadProductData()
        {
            NameBox.Text = _editingProduct.Name;
            DescriptionBox.Text = _editingProduct.Description;
            PriceBox.Text = _editingProduct.Price.ToString();
            StockBox.Text = _editingProduct.StockQuantity.ToString();
            CategoryCombo.SelectedValue = _editingProduct.CategoryId;
            ManufacturerCombo.SelectedValue = _editingProduct.ManufacturerId;
            if (!string.IsNullOrEmpty(_editingProduct.ImagePath))
            {
                ImagePathBox.Text = _editingProduct.ImagePath;
                string fullPath = ProjectHelper.GetFullImagePath(_editingProduct.ImagePath);
                if (File.Exists(fullPath))
                {
                    PreviewImage.Source = new BitmapImage(new Uri(fullPath));
                }
            }

            if (_editingProduct.KeysCount.HasValue)
                KeysCountCombo.SelectedItem = KeysCountCombo.Items.OfType<ComboBoxItem>().FirstOrDefault(i => Convert.ToInt32(i.Tag) == _editingProduct.KeysCount.Value);
            if (_editingProduct.StringsCount.HasValue)
                StringsCountCombo.SelectedItem = StringsCountCombo.Items.OfType<ComboBoxItem>().FirstOrDefault(i => Convert.ToInt32(i.Tag) == _editingProduct.StringsCount.Value);
            BodyShapeCombo.Text = _editingProduct.BodyShape;
            NeckMaterialCombo.Text = _editingProduct.NeckMaterial;
            if (_editingProduct.Diameter.HasValue)
                DiameterCombo.SelectedItem = DiameterCombo.Items.OfType<ComboBoxItem>().FirstOrDefault(i => Convert.ToInt32(i.Tag) == _editingProduct.Diameter.Value);
            DrumMaterialCombo.Text = _editingProduct.DrumMaterial;
            DrumTypeCombo.SelectedItem = _editingProduct.DrumType;
            WindKeyCombo.SelectedItem = _editingProduct.WindKey;
            WindMaterialCombo.Text = _editingProduct.WindMaterial;

            UpdateSpecFieldsVisibility();
        }

        private void UpdateSpecFieldsVisibility()
        {
            KeysPanel.Visibility = Visibility.Collapsed;
            StringsPanel.Visibility = Visibility.Collapsed;
            BodyShapePanel.Visibility = Visibility.Collapsed;
            NeckMaterialPanel.Visibility = Visibility.Collapsed;
            DrumPanel.Visibility = Visibility.Collapsed;
            WindPanel.Visibility = Visibility.Collapsed;

            if (CategoryCombo.SelectedValue == null) return;

            var selectedCategoryId = (int)CategoryCombo.SelectedValue;
            var category = _db.Categories.Include(c => c.ParentCategory).FirstOrDefault(c => c.CategoryId == selectedCategoryId);
            var rootCategory = GetRootCategory(category);
            if (rootCategory == null) return;

            switch (rootCategory.Name)
            {
                case "Клавишные":
                    KeysPanel.Visibility = Visibility.Visible;
                    break;
                case "Струнные":
                    StringsPanel.Visibility = Visibility.Visible;
                    BodyShapePanel.Visibility = Visibility.Visible;
                    NeckMaterialPanel.Visibility = Visibility.Visible;
                    break;
                case "Ударные":
                    DrumPanel.Visibility = Visibility.Visible;
                    break;
                case "Духовые":
                    WindPanel.Visibility = Visibility.Visible;
                    break;
            }
        }



        private Category GetRootCategory(Category category)
        {
            while (category.ParentCategoryId != null)
                category = _db.Categories.FirstOrDefault(c => c.CategoryId == category.ParentCategoryId);
            return category;
        }

        private void SelectImage_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "PNG files (*.png)|*.png|All files (*.*)|*.*";
            dialog.FilterIndex = 1;
            if(dialog.ShowDialog() == true)
            {
                _selectedImagePath = dialog.FileName;
                ImagePathBox.Text = _selectedImagePath;

                PreviewImage.Source = new BitmapImage(new Uri(_selectedImagePath));
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(PriceBox.Text, out decimal price))
            {
                MessageBox.Show("Некорректная цена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(StockBox.Text, out int stock))
            {
                MessageBox.Show("Некорректное количество.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (CategoryCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (ManufacturerCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите производителя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string? savedImagePath = null;
            if (!string.IsNullOrEmpty(_selectedImagePath))
            {
                savedImagePath = CopyImageToProject(_selectedImagePath);
                if (savedImagePath == null)
                {
                    MessageBox.Show("Не удалось сохранить изображение.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            else if (IsEditMode && !string.IsNullOrEmpty(_editingProduct.ImagePath))
            {
                savedImagePath = _editingProduct.ImagePath;
            }

            if(IsEditMode && _editingProduct != null)
            {
                _editingProduct.Name = NameBox.Text;
                _editingProduct.Description = DescriptionBox.Text;
                _editingProduct.Price = price;
                _editingProduct.StockQuantity = stock;
                _editingProduct.CategoryId = (int)CategoryCombo.SelectedValue;
                _editingProduct.ManufacturerId = (int)ManufacturerCombo.SelectedValue;
                _editingProduct.ImagePath = savedImagePath;
                _editingProduct.KeysCount = (KeysPanel.Visibility == Visibility.Visible && KeysCountCombo.SelectedItem is ComboBoxItem keysItem && int.TryParse(keysItem.Tag?.ToString(), out int keysVal)) ? keysVal : null;
                _editingProduct.StringsCount = (StringsPanel.Visibility == Visibility.Visible && StringsCountCombo.SelectedItem is ComboBoxItem stringsItem && int.TryParse(stringsItem.Tag?.ToString(), out int stringsVal)) ? stringsVal : null;
                _editingProduct.BodyShape = BodyShapePanel.Visibility == Visibility.Visible ? BodyShapeCombo.Text : null;
                _editingProduct.NeckMaterial = NeckMaterialPanel.Visibility == Visibility.Visible ? NeckMaterialCombo.Text : null;
                _editingProduct.Diameter = (DrumPanel.Visibility == Visibility.Visible && DiameterCombo.SelectedItem is ComboBoxItem diamItem && int.TryParse(diamItem.Tag?.ToString(), out int diamVal)) ? diamVal : null;
                _editingProduct.DrumMaterial = DrumPanel.Visibility == Visibility.Visible ? DrumMaterialCombo.Text : null;
                _editingProduct.DrumType = DrumPanel.Visibility == Visibility.Visible ? (DrumTypeCombo.SelectedItem as ComboBoxItem)?.Content.ToString() : null;
                _editingProduct.WindKey = WindPanel.Visibility == Visibility.Visible ? (WindKeyCombo.SelectedItem as ComboBoxItem)?.Content.ToString() : null;
                _editingProduct.WindMaterial = WindPanel.Visibility == Visibility.Visible ? WindMaterialCombo.Text : null;
                NewProduct = _editingProduct;
            }
            else
            {
                NewProduct = new Product
                {
                    Name = NameBox.Text,
                    Description = DescriptionBox.Text,
                    Price = price,
                    StockQuantity = stock,
                    CategoryId = (int)CategoryCombo.SelectedValue,
                    ManufacturerId = (int)ManufacturerCombo.SelectedValue,
                    ImagePath = savedImagePath,
                    CreatedAt = DateTime.Now,
                    KeysCount = (KeysPanel.Visibility == Visibility.Visible && KeysCountCombo.SelectedItem is ComboBoxItem keysItem && int.TryParse(keysItem.Tag?.ToString(), out int keysVal)) ? keysVal : null,
                    StringsCount = (StringsPanel.Visibility == Visibility.Visible && StringsCountCombo.SelectedItem is ComboBoxItem stringsItem && int.TryParse(stringsItem.Tag?.ToString(), out int stringsVal)) ? stringsVal : null,
                    BodyShape = BodyShapePanel.Visibility == Visibility.Visible ? BodyShapeCombo.Text : null,
                    NeckMaterial = NeckMaterialPanel.Visibility == Visibility.Visible ? NeckMaterialCombo.Text : null,
                    Diameter = (DrumPanel.Visibility == Visibility.Visible && DiameterCombo.SelectedItem is ComboBoxItem diamItem && int.TryParse(diamItem.Tag?.ToString(), out int diamVal)) ? diamVal : null,
                    DrumMaterial = DrumPanel.Visibility == Visibility.Visible ? DrumMaterialCombo.Text : null,
                    DrumType = DrumPanel.Visibility == Visibility.Visible ? (DrumTypeCombo.SelectedItem as ComboBoxItem)?.Content.ToString() : null,
                    WindKey = WindPanel.Visibility == Visibility.Visible ? (WindKeyCombo.SelectedItem as ComboBoxItem)?.Content.ToString() : null,
                    WindMaterial = WindPanel.Visibility == Visibility.Visible ? WindMaterialCombo.Text : null
                };
            }

            DialogResult = true;
            Close();
        }

        private string? CopyImageToProject(string sourceFilePath)
        {
            try
            {
                string projectDir = ProjectHelper.GetProjectDirectory();
                string imagesFolder = Path.Combine(projectDir, "Images");
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string extension = Path.GetExtension(sourceFilePath);
                string fileName = $"{Guid.NewGuid()}{extension}";
                string destPath = Path.Combine(imagesFolder, fileName);
                File.Copy(sourceFilePath, destPath, overwrite: false);
                return Path.Combine("Images", fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка копирования изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
        private string GetProjectImagesFolder()
        {
            var directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (directory != null && !directory.GetFiles("*.csproj").Any())
            {
                directory = directory.Parent;
            }
            if (directory == null)
                throw new Exception("Не удалось найти корень проекта.");

            string imagesFolder = Path.Combine(directory.FullName, "Images");
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);
            return imagesFolder;
        }
        private void CategoryCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSpecFieldsVisibility();
        }
    }
}
