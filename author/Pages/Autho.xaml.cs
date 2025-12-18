using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using author.Models;
using author.Services;
using System.Threading;

namespace author.Pages
{
    /// <summary>
    /// Логика взаимодействия для Autho.xaml
    /// </summary>
    public partial class Autho : Page
    {
        int click;
        DispatcherTimer timer;

        public Autho()
        {
            InitializeComponent();
            tbCaptcha.Visibility = Visibility.Hidden;
            tblCaptcha.Visibility = Visibility.Hidden;
            tbTimer.Foreground = Brushes.Red;

            timer = new DispatcherTimer();
            timer.Tick += new EventHandler(dispatcherTimer_Tick);
            timer.Interval = TimeSpan.FromSeconds(1);

            click = 0;

            if (DateTime.Now - Properties.Settings.Default.blockTime < new TimeSpan(0, 0, 10))
            {
                timer.Start();
            }
        }
        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            if (DateTime.Now - Properties.Settings.Default.blockTime < new TimeSpan(0, 0, 10))
            {
                btnEnter.Visibility = Visibility.Hidden;
                btnEnterGuest.Visibility = Visibility.Hidden;
                tbTimer.Text = $"До конца блокировки: {(TimeSpan.FromSeconds(10)-(DateTime.Now - Properties.Settings.Default.blockTime)).Seconds}";
            }
            else
            {
                btnEnter.Visibility = Visibility.Visible;
                btnEnterGuest.Visibility = Visibility.Visible;
                tbTimer.Text = "";
                timer.Stop();
            }
        }
        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            if (Client.GetDayTime() != null)
                NavigationService.Navigate(new Client(null, "Guest"));
        }

        private void GenerateCapctcha()
        {
            tbCaptcha.Visibility = Visibility.Visible;
            tblCaptcha.Visibility = Visibility.Visible;

            string capctchaText = CapchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = capctchaText;
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough;
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            click += 1;
            string login = tbLogin.Text.Trim();
            string password = Hash.HashPassword(tbPassword.Text.Trim());

            var db = Helper.GetContext();
            var user = db.Employees.Where(x => x.Email == login && x.Password == password).FirstOrDefault();
            if (click == 1)
            {
                if (user != null /*&& Client.GetDayTime() != null*/)
                {
                    Properties.Settings.Default.badEntryCount = 0;
                    Properties.Settings.Default.Save();
                    MessageBox.Show("Вы вошли под: " + user.Positions.Title.ToString());
                    LoadPage(user.Positions.Title.ToString(), user);
                }
                else
                {
                    Properties.Settings.Default.badEntryCount++;
                    Properties.Settings.Default.Save();
                    MessageBox.Show($"Вы ввели логин или пароль неверно! {Properties.Settings.Default.badEntryCount}");
                    tbPassword.Text = "";
                    GenerateCapctcha();
                }
            }
            else if (click > 1)
            {
                if (user != null && tbCaptcha.Text == tblCaptcha.Text /*&& Client.GetDayTime() != null*/)
                {
                    Properties.Settings.Default.badEntryCount = 0;
                    Properties.Settings.Default.Save();
                    MessageBox.Show("Вы вошли под: " + user.Positions.Title.ToString());
                    LoadPage(user.Positions.Title.ToString(), user);
                }
                else
                {
                    Properties.Settings.Default.badEntryCount++;
                    Properties.Settings.Default.Save();
                    tbPassword.Text = "";
                    MessageBox.Show($"Введите данные заново! {Properties.Settings.Default.badEntryCount}");
                }
            }
            if (Properties.Settings.Default.badEntryCount >= 3)
            {
                Properties.Settings.Default.badEntryCount = 0;
                Properties.Settings.Default.blockTime = DateTime.Now;
                Properties.Settings.Default.Save();
                timer.Start();
            }
        }

        private void LoadPage(string _role, Employees user)
        {
            click = 0;
            switch (_role)
            {
                case "Администратор":
                    NavigationService.Navigate(new Client(user, "Администратор"));
                    break;
                default:
                    NavigationService.Navigate(new Client(user, "Сотрудник"));
                    break;
            }
        }
    }
}
