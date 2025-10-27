using System;
using System.Linq;
using System.Windows;

namespace RulShop
{
    public partial class OrderDetailsWindow : Window
    {
        private RulShopEntities _context;
        private Orders _order;

        public OrderDetailsWindow(Orders order)
        {
            InitializeComponent();
            _context = new RulShopEntities();
            _order = order;
            LoadOrderDetails();
        }

        private void LoadOrderDetails()
        {
            try
            {
                // Загружаем полные данные заказа
                var order = _context.Orders
                    .Include("OrderItems")
                    .Include("OrderItems.Products")
                    .Include("PickupPoints")
                    .FirstOrDefault(o => o.OrderId == _order.OrderId);

                if (order == null) return;

                // Основная информация
                tbOrderNumber.Text = order.OrderNumber;
                tbOrderDate.Text = string.Format("{0:dd.MM.yyyy HH:mm}", order.OrderDate);
                tbStatus.Text = order.Status;
                tbTotalAmount.Text = string.Format("{0:0.00}₽", order.TotalAmount);

                // Товары в заказе
                var orderItems = order.OrderItems.Select(oi => new
                {
                    oi.Products,
                    oi.UnitPrice,
                    oi.Quantity,
                    LineTotal = oi.UnitPrice * oi.Quantity
                }).ToList();

                dgOrderItems.ItemsSource = orderItems;

                // Информация о клиенте
                tbCustomerName.Text = order.CustomerName;
                tbCustomerPhone.Text = order.CustomerPhone;
                tbCustomerEmail.Text = order.CustomerEmail;

                // Информация о пункте выдачи
                if (order.PickupPoints != null)
                {
                    tbPickupPointName.Text = order.PickupPoints.Name;
                    tbPickupPointAddress.Text = order.PickupPoints.Address;
                    tbPickupPointPhone.Text = order.PickupPoints.Phone;
                    tbPickupPointHours.Text = order.PickupPoints.WorkingHours;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки деталей заказа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}