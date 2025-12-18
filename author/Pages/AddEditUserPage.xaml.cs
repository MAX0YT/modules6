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
using System.Windows.Navigation;
using System.Windows.Shapes;
using author.Models;
using System.ComponentModel.DataAnnotations;
using author.Services;

namespace author.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditUserPage.xaml
    /// </summary>
    public partial class AddEditUserPage : Page
    {
        private Employees currentUser;
        private MineralsEntities _context;
        private bool passwordChanged;
        private bool isTriedValidate;
        public AddEditUserPage(Employees user)
        {
            InitializeComponent();
            currentUser = user;
            _context = Helper.GetContext();
            cmbDepartment.ItemsSource = Departments();
            cmbPosition.ItemsSource = Positions();
            Clear();
        }

        private void tbSurname_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (isTriedValidate)
                Validate();
        }

        private void tbName_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (isTriedValidate)
                Validate();
        }

        private void tbPatronymic_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (isTriedValidate)
                Validate();
        }

        private void tbPhone_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (isTriedValidate)
                Validate();
        }

        private void cmbPosition_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isTriedValidate)
                Validate();
        }

        private void cmbDepartment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isTriedValidate)
                Validate();
        }
        private void tbEmail_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (isTriedValidate)
                Validate();
        }

        private void tbPassword_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (isTriedValidate)
                Validate();
        }
        public List<string> Positions()
        {
            List<string> str = new List<string>();
            str.AddRange(Helper.GetContext().Positions.Select(pos => pos.Title).ToList());
            return str;
        }
        public List<string> Departments()
        {
            List<string> str = new List<string>();
            str.Add("");
            str.AddRange(Helper.GetContext().Departments.Select(dep => dep.Name).ToList());
            return str;
        }
        private bool Validate()
        {
            bool isValidated = true;
            isTriedValidate = true;
            Employees user = new Employees();
            user.Surname = (tbSurname.Text == "") ? null : tbSurname.Text;
            user.Name = (tbName.Text == "") ? null : tbName.Text;
            user.Patronymic = tbPatronymic.Text;
            user.Phone = tbPhone.Text;
            string position = (string)cmbPosition.SelectedItem;
            string department = (string)cmbDepartment.SelectedItem;
            user.Email = tbEmail.Text;
            user.Password = tbPassword.Text;
            bool? isActive = cbIsActive.IsChecked;
            DateTime? hireDate = dtpHireDate.SelectedDate;
            
            txtWarning.Text = "";

            var context = new ValidationContext(user);
            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            if (!Validator.TryValidateObject(user, context, results, true))
            {
                foreach (var error in results)
                {
                    txtWarning.Text += $"{error.ErrorMessage}\n";
                }
                isValidated = false;
            }

            if (!_context.Positions.Any(pos => pos.Title == position))
            {
                txtWarning.Text += "Должность не найдена!\n";
                isValidated = false;
            }

            if (!_context.Departments.Any(dep => dep.Name == department) && department != "")
            {
                txtWarning.Text += "Департамент не найден!\n";
                isValidated = false;
            }

            return isValidated;
        }
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            Clear();
        }
        private void Clear()
        {
            isTriedValidate = false;
            passwordChanged = false;
            if (currentUser == null)
                newUserClear();
            else
                userClear();
            Validate();
        }
        private void newUserClear()
        {
            tbSurname.Text = "";
            tbName.Text = "";
            tbPatronymic.Text = "";
            tbPhone.Text = "";
            cmbDepartment.SelectedIndex = 0;
            cmbPosition.SelectedIndex = 0;
            tbEmail.Text = "";
            tbPassword.Text = "";
            cbIsActive.IsChecked = false;
            dtpHireDate.SelectedDate = null;
        }
        private void userClear()
        {
            tbSurname.Text = currentUser.Surname;
            tbName.Text = currentUser.Name;
            tbPatronymic.Text = currentUser.Patronymic;
            tbPhone.Text = currentUser.Phone;
            if (currentUser.DepartmentID == null)
                cmbDepartment.SelectedIndex = 0;
            else
                cmbDepartment.SelectedIndex = Departments().IndexOf(currentUser.Departments1.Name);
            cmbPosition.SelectedIndex = Positions().IndexOf(currentUser.Positions.Title);
            tbEmail.Text = currentUser.Email;
            tbPassword.Text = "*****";
            cbIsActive.IsChecked = currentUser.IsActive;
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {

            if (Validate())
            {
                if (currentUser != null)
                    ChangeUser();
                else
                    CreateUser();
            }
        }
        private void tbPassword_GotFocus(object sender, RoutedEventArgs e)
        {
            if (!passwordChanged)
            {
                var result = MessageBox.Show("Внимание! Сейчас, вы измените пароль. " +
                                "Если вы хотите вернуть прошлый пароль, или оставить его пустым " +
                                "(в случае нового пользователя) потом вы сможете нажать очистить, " +
                                "изменить пароль?",
                                "Внимание!",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Warning, MessageBoxResult.Yes);
                switch (result)
                {
                    case (MessageBoxResult.Yes):
                        {
                            passwordChanged = true;
                            break;
                        }
                    case (MessageBoxResult.No):
                        {
                            Keyboard.ClearFocus();
                            btnSave.Focus();
                            break;
                        }
                }
            }
        }
        private void CreateUser()
        {
            try
            {
                var user = new Employees();
                string surname = tbSurname.Text;
                string name = tbName.Text;
                string patronymic = tbPatronymic.Text;
                string phone = tbPhone.Text;
                string position = (string)cmbPosition.SelectedItem;
                string department = (string)cmbDepartment.SelectedItem;
                string email = tbEmail.Text;
                string password = tbPassword.Text;
                bool? isActive = cbIsActive.IsChecked;
                DateTime? hireDate = dtpHireDate.SelectedDate;

                user.ID = _context.Employees.OrderByDescending(x => x.ID).ToList()[0].ID + 1;
                user.Surname = surname;
                user.Name = name;
                user.Patronymic = (patronymic == "") ? null : patronymic;
                user.Phone = (phone == "") ? null : phone;
                user.PositionID = _context.Positions.Where(x => x.Title == position).ToList()[0].ID;
                if (department == "")
                    user.DepartmentID = null;
                else
                    user.DepartmentID = _context.Departments.Where(x => x.Name == department).ToList()[0].ID;
                user.Email = (email == "") ? null : email;
                user.IsActive = isActive;
                user.HireDate = hireDate;
                if (!passwordChanged)
                    user.Password = null;
                else
                    user.Password = Hash.HashPassword(password);
                _context.Employees.Add(user);
                _context.SaveChanges();
                MessageBox.Show("Пользователь добавлен");
                NavigationService.GoBack();
            }
            catch
            {
                MessageBox.Show("Пользователь не добавлен");
            }
        }
        private void ChangeUser()
        {
            try
            {
                string surname = tbSurname.Text;
                string name = tbName.Text;
                string patronymic = tbPatronymic.Text;
                string phone = tbPhone.Text;
                string position = (string)cmbPosition.SelectedItem;
                string department = (string)cmbDepartment.SelectedItem;
                string email = tbEmail.Text;
                string password = tbPassword.Text;
                bool? isActive = cbIsActive.IsChecked;
                DateTime? hireDate = dtpHireDate.SelectedDate;

                currentUser.Surname = surname;
                currentUser.Name = name;
                currentUser.Patronymic = (patronymic == "") ? null : patronymic;
                currentUser.Phone = (phone == "") ? null : phone;
                currentUser.PositionID = _context.Positions.Where(x => x.Title == position).ToList()[0].ID;
                if (department == "")
                    currentUser.DepartmentID = null;
                else
                    currentUser.DepartmentID = _context.Departments.Where(x => x.Name == department).ToList()[0].ID;
                currentUser.Email = (email == "") ? null : email;
                currentUser.IsActive = isActive;
                currentUser.HireDate = hireDate;
                if (passwordChanged)
                    currentUser.Password = Hash.HashPassword(password);
                _context.SaveChanges();
                MessageBox.Show("Пользователь изменён");
                NavigationService.GoBack();
            }
            catch
            {
                MessageBox.Show("Пользователь не изменён");
            }
        }
    }
}
