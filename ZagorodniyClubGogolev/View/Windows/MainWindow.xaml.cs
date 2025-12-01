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
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Clubs> clubs = App.context.Clubs.ToList();
        public MainWindow()
        {
            InitializeComponent();
            ListDG.ItemsSource = clubs;

            TypeCmb.SelectedValuePath = "id";
            TypeCmb.DisplayMemberPath = "Name";
            TypeCmb.ItemsSource= App.context.TypeCLub.ToList();
        }

        private void SearchBtn_Click(object sender, RoutedEventArgs e)
        {

            if (TypeCmb.SelectedIndex == 0 && !string.IsNullOrEmpty(SearchTB.Text))
            {
               
                ListDG.ItemsSource = clubs.Where(u => u.Name.ToLower().Contains(SearchTB.Text.ToLower()) && u.TypeClubID == 1);

            }
            else if (TypeCmb.SelectedIndex == 1 && !string.IsNullOrEmpty(SearchTB.Text))
            {
                ListDG.ItemsSource = clubs.Where(u => u.Name.ToLower().Contains(SearchTB.Text.ToLower()) && u.TypeClubID == 2);
            }
            else
            {
                MessageBox.Show("Выберите тип и название");
            };

            
        }
    }
}
