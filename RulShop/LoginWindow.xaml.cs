using System;
using System.Linq;
using System.Windows;

namespace RulShop
{
    public partial class LoginWindow : Window
    {
        private RulShopEntities _context;
        public Users CurrentUser { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
            _context = new RulShopEntities();
            tbUsername.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = tbUsername.Text.Trim();
            string password = pbPassword.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите имя пользователя и пароль");
                return;
            }

            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user != null)
                {
                    CurrentUser = user;
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowError("Неверное имя пользователя или пароль");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка входа: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            tbError.Text = message;
            tbError.Visibility = Visibility.Visible;
        }
    }
}