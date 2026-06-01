using OOOShoe.Codes;
using OOOShoe.Data;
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

namespace OOOShoe.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        ShoeDbContext db;
        public AuthorizationPage()
        {
            InitializeComponent();
            db = new ShoeDbContext();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbLogin.Text))
            {
                MessageBox.Show("ВЫ не ввели логин");
                TbLogin.Focus();
                return;
            }
            if (string.IsNullOrEmpty(TbPassword.Text))
            {
                MessageBox.Show("ВЫ не ввели пароль");
                TbLogin.Focus();
                return;
            }

            User user = db.Users.Where(u => u.Login == TbLogin.Text).FirstOrDefault();
            if (user != null)
            {
                MessageBox.Show("Такого логина нет в системе","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if(user.Password.Trim() == TbPassword.Text)
            {
                StaticObjects.user = user;
                StaticObjects.fioLabel.Content = user.UserName;
                if(db.Roles.Find(user.RoleId).Name.Trim() == "Администратор")
                {
                    StaticObjects.desktopFrame.Navigate(new AdminPage());
                }
                else if (db.Roles.Find(user.RoleId).Name.Trim() == "Менеджер")
                {
                    StaticObjects.desktopFrame.Navigate(new ManagerPage());
                }
                else if (db.Roles.Find(user.RoleId).Name.Trim() == "Авторизированныый клиент")
                {
                    StaticObjects.desktopFrame.Navigate(new ClientPage());
                }
            }
        }

        private void btnGuestLogin_Click(object sender, RoutedEventArgs e)
        {
            StaticObjects.desktopFrame.Navigate(new GuestPage());
        }
    }
}
