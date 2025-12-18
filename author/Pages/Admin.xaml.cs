using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using author.Models;
using author.Services;

namespace author.Pages
{
    /// <summary>
    /// Логика взаимодействия для Admin.xaml
    /// </summary>
    public partial class Admin : Page
    {
        private MineralsEntities _context;
        Employees user;
        List<User> users;
        List<User> changedUsers;
        public Admin(Employees user)
        {
            InitializeComponent();

            _context = Helper.GetContext();

            var employees = _context.Employees.ToList();
            users = employees.Select(us => new User
            {
                FIO = us.Surname + " " + us.Name + " " + us.Patronymic,
                Position = us.Positions.Title,
                Email = us.Email,
                Phone = us.Phone,
                Department = (us.DepartmentID == null) ? "" : us.Departments1.Name,
                Employee = us
            }).ToList();
            lViewUsers.ItemsSource = users;
            txtAllAmount.Text = $"{users.Count()}";
            DataContext = this;
            this.user = user;
            cmbSorting.ItemsSource = SortingList();
            cmbFilter.ItemsSource = FilterList();
        }
        public string[] SortingList()
        {
            string[] strs = {"ID", "FIO", "Position", "Department" };
            return strs;
        }
        public List<string> FilterList()
        {
            List<string> str = new List<string>();
            str.Add("");
            str.AddRange(Helper.GetContext().Positions.Select(pos => pos.Title).ToList());
            return str;
        }
        public void UpdateList()
        {
            changedUsers = new List<User>(users);
            if ((string)cmbFilter.SelectedItem != "")
            {
                changedUsers = changedUsers.Where(us => us.Position == (string)cmbFilter.SelectedItem).ToList();
            }
            switch (cmbSorting.SelectedItem)
            {
                case "FIO":
                    {
                        changedUsers = changedUsers.OrderBy(us => us.FIO).ToList();
                        break;
                    }
                case "Position":
                    {
                        changedUsers = changedUsers.OrderBy(us => us.Position).ToList();
                        break;
                    }
                case "Department":
                    {
                        changedUsers = changedUsers.OrderBy(us => us.Department).ToList();
                        break;
                    }
            }
            if (txtSearch.Text != "")
            {
                changedUsers = changedUsers.Where(us => us.FIO.Contains(txtSearch.Text)).ToList();
            }
            txtResultCount.Text = changedUsers.Count().ToString();
            lViewUsers.ItemsSource = changedUsers;
            btnUser.Visibility = Visibility.Collapsed;
        }
        private void lViewUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new AddEditUserPage((lViewUsers.SelectedItem as User).Employee));
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var employees = _context.Employees.ToList();
            users = employees.Select(us => new User
            {
                FIO = us.Surname + " " + us.Name + " " + us.Patronymic,
                Position = us.Positions.Title,
                Email = us.Email,
                Phone = us.Phone,
                Department = (us.DepartmentID == null) ? "" : us.Departments1.Name,
                Employee = us
            }).ToList();
            lViewUsers.ItemsSource = users;
            txtAllAmount.Text = $"{users.Count()}";
            UpdateList();
        }

        private void txtSearch_SelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdateList();
        }

        private void cmbSorting_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditUserPage(null));
        }

        private void btnUser_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditUserPage((lViewUsers.SelectedItem as User).Employee));
        }

        private void btnAddNewUser_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditUserPage(null));
        }

        private void lViewUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lViewUsers.SelectedIndex != -1)
                btnUser.Visibility = Visibility.Visible;
            else
                btnUser.Visibility = Visibility.Collapsed;
        }
    }
}
