using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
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
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {

        public RegistrationWindow()
        {
            InitializeComponent();

        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            

            if (string.IsNullOrEmpty(LoginTB.Text) && string.IsNullOrEmpty(PassPB.Password) && string.IsNullOrEmpty(RepeatPassPB.Password) && string.IsNullOrEmpty(EmailTB.Text))
            {
                MessageBox.Show("Введите данные!");
            }
            else
            {
                bool regAcc=App.context.User.Any(u=>u.Login==LoginTB.Text);
                if(regAcc == false)
                {
                    
                if (PassPB.Password == RepeatPassPB.Password)
                {
                    User user = new User()
                    {
                        Login = LoginTB.Text,
                        Email = EmailTB.Text,
                        Password = PassPB.Password,
                        RoleID = 2,
                        Phone = PhoneTB.Text,
                    };


                    App.context.User.Add(user);
                    App.context.SaveChanges();

                    MainWindow main = new MainWindow();
                    main.Show();
                    this.Close();

                }

                else
                {
                    MessageBox.Show("Пароли не совпадают");
                }
                }
                else
                {
                    MessageBox.Show("Логин уже существует");
                }
            }
        }
    }
}
