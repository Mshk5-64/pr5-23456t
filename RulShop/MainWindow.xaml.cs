using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RulShop
{
    public partial class MainWindow : Window
    {
        private RulShopEntities _context;
        private Users _currentUser;
        private List<CartItem> _cartItems;
        private List<string> _categories;

        public class CartItem
        {
            public Products Product { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice => Product.Price;
            public decimal TotalPrice => UnitPrice * Quantity;
        }

        public MainWindow()
        {
            InitializeComponent();
            _context = new RulShopEntities();
            _cartItems = new List<CartItem>();

            try
            {
                InitializeApp();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации приложения: {ex.Message}");
            }
        }

        private void InitializeApp()
        {
            LoadCategories();
            LoadProducts();
            LoadPickupPoints();
            InitializeOrderStatusFilter();
            UpdateUI();
        }

        private void LoadCategories()
        {
            try
            {
                _categories = _context.Products
                    .Where(p => p.IsActive)
                    .Select(p => p.Category)
                    .Distinct()
                    .ToList();

                cbCategory.Items.Clear();
                cbCategory.Items.Add("Все категории");

                foreach (var category in _categories)
                {
                    cbCategory.Items.Add(category);
                }

                cbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private void InitializeOrderStatusFilter()
        {
            try
            {
                cbOrderStatus.Items.Clear();
                cbOrderStatus.Items.Add("Все статусы");
                cbOrderStatus.Items.Add("Pending");
                cbOrderStatus.Items.Add("Confirmed");
                cbOrderStatus.Items.Add("Completed");
                cbOrderStatus.Items.Add("Cancelled");
                cbOrderStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации фильтра статусов: {ex.Message}");
            }
        }

        private void LoadProducts(string category = null, string searchText = null)
        {
            try
            {
                IQueryable<Products> query = _context.Products.Where(p => p.IsActive);

                if (!string.IsNullOrEmpty(category) && category != "Все категории")
                {
                    query = query.Where(p => p.Category == category);
                }

                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(p => p.Name.Contains(searchText) ||
                                           p.Description.Contains(searchText) ||
                                           p.Brand.Contains(searchText));
                }

                var products = query.ToList();
                dgProducts.ItemsSource = products;

                // Всегда загружаем все товары для админки, но показываем только если пользователь админ/менеджер
                var allProducts = _context.Products.ToList();
                dgAllProducts.ItemsSource = allProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}");
            }
        }

        private void LoadAllProducts()
        {
            try
            {
                var allProducts = _context.Products.ToList();
                dgAllProducts.ItemsSource = allProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки всех товаров: {ex.Message}");
            }
        }

        private void LoadPickupPoints()
        {
            try
            {
                var points = _context.PickupPoints.ToList();
                cbPickupPoints.ItemsSource = points;
                if (points.Any()) cbPickupPoints.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пунктов выдачи: {ex.Message}");
            }
        }

        private void LoadUserOrders()
        {
            if (_currentUser == null) return;

            try
            {
                var orders = _context.Orders
                    .Where(o => o.UserId == _currentUser.UserId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();
                dgMyOrders.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private void LoadAllOrders(string status = null)
        {
            try
            {
                IQueryable<Orders> query = _context.Orders;

                if (!string.IsNullOrEmpty(status) && status != "Все статусы")
                {
                    query = query.Where(o => o.Status == status);
                }

                var orders = query.OrderByDescending(o => o.OrderDate).ToList();
                dgAllOrders.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private void UpdateUI()
        {
            // Обновляем информацию о пользователе
            if (_currentUser == null)
            {
                tbCurrentUser.Text = "Неавторизованный";
                btnLogin.Visibility = Visibility.Visible;
                btnRegister.Visibility = Visibility.Visible;
                btnLogout.Visibility = Visibility.Collapsed;

                // Скрываем вкладки для неавторизованных
                tabMyOrders.Visibility = Visibility.Collapsed;
                tabManageProducts.Visibility = Visibility.Collapsed;
                tabAllOrders.Visibility = Visibility.Collapsed;
            }
            else
            {
                tbCurrentUser.Text = _currentUser.FullName;
                btnLogin.Visibility = Visibility.Collapsed;
                btnRegister.Visibility = Visibility.Collapsed;
                btnLogout.Visibility = Visibility.Visible;

                // Показываем вкладки в зависимости от роли
                tabMyOrders.Visibility = Visibility.Visible;
                LoadUserOrders();

                if (_currentUser.Role == "Administrator" || _currentUser.Role == "Manager")
                {
                    tabManageProducts.Visibility = Visibility.Visible;
                    tabAllOrders.Visibility = Visibility.Visible;
                    LoadAllProducts(); // Загружаем товары для управления
                    LoadAllOrders();
                }
                else
                {
                    tabManageProducts.Visibility = Visibility.Collapsed;
                    tabAllOrders.Visibility = Visibility.Collapsed;
                }
            }

            UpdateCartInfo();
        }

        private void UpdateCartInfo()
        {
            var totalItems = _cartItems.Sum(item => item.Quantity);
            var totalAmount = _cartItems.Sum(item => item.TotalPrice);
            tbCartInfo.Text = $"Товаров: {totalItems} | Сумма: {totalAmount}₽";

            // Обновляем DataGrid корзины - убираем пустую строку
            dgCart.ItemsSource = null;
            if (_cartItems.Any())
            {
                dgCart.ItemsSource = _cartItems;
            }

            // Обновляем итоговую сумму в корзине
            tbTotalAmount.Text = $"Итого: {totalAmount}₽";
        }

        // ========== ОБРАБОТЧИКИ СОБЫТИЙ ==========

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            if (loginWindow.ShowDialog() == true)
            {
                _currentUser = loginWindow.CurrentUser;
                UpdateUI();
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            if (registerWindow.ShowDialog() == true)
            {
                MessageBox.Show("Регистрация успешна! Теперь вы можете войти в систему.", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            _currentUser = null;
            _cartItems.Clear();
            UpdateUI();
            MessageBox.Show("Вы вышли из системы.", "Выход",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbCategory.SelectedItem != null)
            {
                string category = cbCategory.SelectedItem.ToString();
                string searchText = tbSearch.Text;
                LoadProducts(category == "Все категории" ? null : category, searchText);
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (cbCategory.SelectedItem != null)
            {
                string category = cbCategory.SelectedItem.ToString();
                if (category == "Все категории") category = null;

                LoadProducts(category, tbSearch.Text);
            }
        }

        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            cbCategory.SelectedIndex = 0;
            tbSearch.Text = "";
            LoadProducts();
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Products product)
            {
                var existingItem = _cartItems.FirstOrDefault(item => item.Product.ProductId == product.ProductId);

                if (existingItem != null)
                {
                    if (existingItem.Quantity < product.StockQuantity)
                    {
                        existingItem.Quantity++;
                    }
                    else
                    {
                        MessageBox.Show("Недостаточно товара на складе!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                else
                {
                    if (product.StockQuantity > 0)
                    {
                        _cartItems.Add(new CartItem { Product = product, Quantity = 1 });
                    }
                    else
                    {
                        MessageBox.Show("Товара нет в наличии!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                UpdateCartInfo();
                tcMain.SelectedItem = tabCart;
                MessageBox.Show("Товар добавлен в корзину!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите товар для добавления в корзину!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnViewCart_Click(object sender, RoutedEventArgs e)
        {
            tcMain.SelectedItem = tabCart;
        }

        private void BtnRemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is CartItem cartItem)
            {
                _cartItems.Remove(cartItem);
                UpdateCartInfo();
            }
        }

        private void BtnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Для оформления заказа необходимо войти в систему!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!_cartItems.Any())
            {
                MessageBox.Show("Корзина пуста!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbPickupPoints.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт выдачи!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var order = new Orders
                {
                    UserId = _currentUser.UserId,
                    OrderDate = DateTime.Now,
                    TotalAmount = _cartItems.Sum(item => item.TotalPrice),
                    Status = "Pending",
                    PickupPointId = ((PickupPoints)cbPickupPoints.SelectedItem).PointId,
                    CustomerName = _currentUser.FullName,
                    CustomerPhone = _currentUser.Phone,
                    CustomerEmail = _currentUser.Email,
                    OrderNumber = $"ORD-{DateTime.Now:yyyyMMdd-HHmmss}"
                };

                _context.Orders.Add(order);
                _context.SaveChanges();

                foreach (var cartItem in _cartItems)
                {
                    var orderItem = new OrderItems
                    {
                        OrderId = order.OrderId,
                        ProductId = cartItem.Product.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.UnitPrice
                    };
                    _context.OrderItems.Add(orderItem);

                    // Обновляем количество товара на складе
                    var product = _context.Products.Find(cartItem.Product.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= cartItem.Quantity;
                    }
                }
                _context.SaveChanges();

                _cartItems.Clear();
                UpdateCartInfo();
                LoadUserOrders();
                LoadProducts(); // Обновляем список товаров после изменения количества

                MessageBox.Show($"Заказ успешно оформлен! Номер заказа: {order.OrderNumber}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnOrderDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Orders order)
            {
                var detailsWindow = new OrderDetailsWindow(order);
                detailsWindow.ShowDialog();
            }
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var productWindow = new ProductWindow();
            if (productWindow.ShowDialog() == true)
            {
                LoadProducts();
                LoadAllProducts();
                LoadCategories();
            }
        }

        private void BtnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgAllProducts.SelectedItem is Products product)
            {
                var productWindow = new ProductWindow(product);
                if (productWindow.ShowDialog() == true)
                {
                    LoadProducts();
                    LoadAllProducts();
                    LoadCategories();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgAllProducts.SelectedItem is Products product)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить товар '{product.Name}'?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    product.IsActive = false;
                    _context.SaveChanges();
                    LoadProducts();
                    LoadAllProducts();
                    LoadCategories();
                    MessageBox.Show("Товар удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DgAllProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе товара
        }

        private void CbOrderStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbOrderStatus.SelectedItem != null)
            {
                string status = cbOrderStatus.SelectedItem.ToString();
                LoadAllOrders(status == "Все статусы" ? null : status);
            }
        }

        private void CbOrderStatusChange_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.DataContext is Orders order)
            {
                try
                {
                    if (comboBox.SelectedItem != null)
                    {
                        string newStatus = (comboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
                        if (!string.IsNullOrEmpty(newStatus))
                        {
                            order.Status = newStatus;
                            _context.SaveChanges();

                            // Обновляем данные
                            LoadAllOrders();
                            LoadUserOrders();

                            MessageBox.Show("Статус заказа обновлен!", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления статуса: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // При переключении на вкладку управления товарами обновляем список
            if (e.Source is TabControl && tabManageProducts.IsSelected)
            {
                LoadAllProducts();
            }
        }
    }
}