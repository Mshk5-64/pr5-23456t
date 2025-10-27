using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace RulShop
{
    public partial class RegisterWindow : Window
    {
        private RulShopEntities _context;

        public RegisterWindow()
        {
            InitializeComponent();
            _context = new RulShopEntities();
            tbFullName.Focus();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string fullName = tbFullName.Text.Trim();
            string username = tbUsername.Text.Trim();
            string password = pbPassword.Password;
            string confirmPassword = pbConfirmPassword.Password;
            string email = tbEmail.Text.Trim();
            string phone = tbPhone.Text.Trim();

            // Валидация
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            {
                ShowError("Заполните все обязательные поля");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("Пароли не совпадают");
                return;
            }

            if (password.Length < 6)
            {
                ShowError("Пароль должен содержать не менее 6 символов");
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowError("Введите корректный email адрес");
                return;
            }

            try
            {
                // Проверка существующего пользователя
                if (_context.Users.Any(u => u.Username == username))
                {
                    ShowError("Пользователь с таким именем уже существует");
                    return;
                }

                if (_context.Users.Any(u => u.Email == email))
                {
                    ShowError("Пользователь с таким email уже существует");
                    return;
                }

                // Создание нового пользователя
                var newUser = new Users
                {
                    FullName = fullName,
                    Username = username,
                    Password = password,
                    Email = email,
                    Phone = phone,
                    Role = "Client",
                    RegistrationDate = DateTime.Now
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка регистрации: {ex.Message}");
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private void ShowError(string message)
        {
            tbError.Text = message;
            tbError.Visibility = Visibility.Visible;
        }
    }
}