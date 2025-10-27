using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace RulShop
{
    public partial class ProductWindow : Window
    {
        private RulShopEntities _context;
        private Products _product;
        private bool _isEditMode;

        public ProductWindow()
        {
            InitializeComponent();
            _context = new RulShopEntities();
            _isEditMode = false;
            Title = "Добавление товара";
        }

        public ProductWindow(Products product) : this()
        {
            _product = product;
            _isEditMode = true;
            Title = "Редактирование товара";
            LoadProductData();
        }

        private void LoadProductData()
        {
            if (_product != null)
            {
                tbName.Text = _product.Name;
                tbDescription.Text = _product.Description;
                tbCategory.Text = _product.Category;
                tbBrand.Text = _product.Brand;
                tbPrice.Text = _product.Price.ToString();
                tbStockQuantity.Text = _product.StockQuantity.ToString();
                tbImagePath.Text = _product.ImageUrl;
                cbIsActive.IsChecked = _product.IsActive;

                // Загружаем изображение для предпросмотра
                UpdateImagePreview(_product.ImageUrl);
            }
        }

        private void BtnBrowseImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp|All files (*.*)|*.*",
                Title = "Выберите изображение товара"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                tbImagePath.Text = openFileDialog.FileName;
                UpdateImagePreview(openFileDialog.FileName);
            }
        }

        private void TbImagePath_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateImagePreview(tbImagePath.Text);
        }

        private void UpdateImagePreview(string imagePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    imgPreview.Source = bitmap;
                }
                else
                {
                    // Устанавливаем изображение по умолчанию
                    imgPreview.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/no-image.png"));
                }
            }
            catch
            {
                imgPreview.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/no-image.png"));
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                if (_isEditMode)
                {
                    // Редактирование существующего товара
                    _product.Name = tbName.Text.Trim();
                    _product.Description = tbDescription.Text.Trim();
                    _product.Category = tbCategory.Text.Trim();
                    _product.Brand = tbBrand.Text.Trim();
                    _product.Price = decimal.Parse(tbPrice.Text);
                    _product.StockQuantity = int.Parse(tbStockQuantity.Text);
                    _product.ImageUrl = tbImagePath.Text.Trim();
                    _product.IsActive = cbIsActive.IsChecked ?? true;
                }
                else
                {
                    // Добавление нового товара
                    var newProduct = new Products
                    {
                        Name = tbName.Text.Trim(),
                        Description = tbDescription.Text.Trim(),
                        Category = tbCategory.Text.Trim(),
                        Brand = tbBrand.Text.Trim(),
                        Price = decimal.Parse(tbPrice.Text),
                        StockQuantity = int.Parse(tbStockQuantity.Text),
                        ImageUrl = tbImagePath.Text.Trim(),
                        IsActive = cbIsActive.IsChecked ?? true,
                        CreatedDate = DateTime.Now
                    };

                    _context.Products.Add(newProduct);
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                ShowError("Введите название товара");
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbCategory.Text))
            {
                ShowError("Введите категорию товара");
                return false;
            }

            if (!decimal.TryParse(tbPrice.Text, out decimal price) || price <= 0)
            {
                ShowError("Введите корректную цену");
                return false;
            }

            if (!int.TryParse(tbStockQuantity.Text, out int stock) || stock < 0)
            {
                ShowError("Введите корректное количество на складе");
                return false;
            }

            tbError.Visibility = Visibility.Collapsed;
            return true;
        }

        private void ShowError(string message)
        {
            tbError.Text = message;
            tbError.Visibility = Visibility.Visible;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}