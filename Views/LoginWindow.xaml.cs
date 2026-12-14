using System.Windows;
using System.Windows.Input;
using PixelShop.Models;
using PixelShop.Services;

namespace PixelShop.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Text = string.Empty;
            string login = LoginTextBox.Text.Trim();
            string password = PasswordInput.Password;
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Введите логин и пароль.", MessageBoxImage.Warning);
                return;
            }

            try
            {
                UserAccount? account = PixelRepository.FindUser(login, password);
                if (account == null)
                {
                    ShowMessage("Неверный логин или пароль.", MessageBoxImage.Warning);
                    return;
                }

                Session.SignIn(account);
                OpenProductList();
            }
            catch (Exception exception)
            {
                ShowMessage(exception.Message, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignInAsGuest();
            OpenProductList();
        }

        private void PasswordInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }

        private void OpenProductList()
        {
            ProductsWindow productsWindow = new ProductsWindow();
            productsWindow.Show();
            Close();
        }

        private void ShowMessage(string message, MessageBoxImage icon)
        {
            ErrorTextBlock.Text = message;
            MessageBox.Show(message, "Авторизация", MessageBoxButton.OK, icon);
        }
    }
}
