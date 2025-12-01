using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ZagorodniyClubGogolev.Model;

namespace ZagorodniyClubGogolev.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationWindow.xaml
    /// </summary>
    public partial class AuthorizationWindow : Window
    {
        public AuthorizationWindow()
        {
            InitializeComponent();
        }
        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginTB.Text) && string.IsNullOrEmpty(PassPB.Password))
            {
                MessageBox.Show("Заполните все поля!", "информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                App.user = App.context.User.FirstOrDefault(u => u.Login == LoginTB.Text && u.Password == PassPB.Password);
                if (App.user != null)
                {
                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void NoAccBtn_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationWindow = new RegistrationWindow();
            registrationWindow.Show();
            this.Close();
        }
    }
}
