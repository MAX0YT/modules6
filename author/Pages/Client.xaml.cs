using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using author.Models;
using System.Timers;

namespace author.Pages
{
    /// <summary>
    /// Логика взаимодействия для Client.xaml
    /// </summary>
    public partial class Client : Page
    {
        string role;
        Employees user;
        DispatcherTimer timer;
        public Client(Employees user, string role)
        {
            InitializeComponent();
            tbTime.Text = GetDayTime();
            this.role = role;
            this.user = null;
            if (role == "Администратор")
                UsersBtn.Visibility = Visibility.Visible;
            if (user != null)
            {
                tbUser.Text = GetUserName(user);
                this.user = user;
            }  
            else
                tbUser.Text = "Гость";
            timer = new DispatcherTimer();
            timer.Tick += new EventHandler(SetTime);
            timer.Interval = TimeSpan.FromMinutes(1);
            timer.Start();
        }
        public static string GetDayTime()
        {
            string DayTime = "";
            int Hour = DateTime.Now.Hour;
            if (Hour < 10 || Hour >= 19)
                DayTime = null;
            else if (Hour < 12)
                DayTime = "Доброе утро!";
            else if (Hour < 17)
                DayTime = "Добрый день!";
            else
                DayTime = "Добрый вечер!";
            return DayTime;
        }
        public static string GetUserName(Employees user)
        {
            string gender = "";
            string name = user.Name;
            return gender + "" + name;
        }
        public void SetTime(object sender, EventArgs e)
        {
            tbTime.Text = GetDayTime();
        }

        private void UsersBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Admin(user));
        }
    }
}
