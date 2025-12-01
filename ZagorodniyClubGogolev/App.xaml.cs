using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using ZagorodniyClubGogolev.Model;

namespace ZagorodniyClubGogolev
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ClubBDEntities1 context = new ClubBDEntities1();
        public static User user = new User();
        public static Clubs club = new Clubs();
    }
}
