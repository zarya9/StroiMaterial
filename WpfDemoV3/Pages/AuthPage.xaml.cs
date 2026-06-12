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
using WpfDemoV3.Classes;

namespace WpfDemoV3.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        
        public AuthPage()
        {
            InitializeComponent();
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginTextBox.Text;
            var password = PasswordBox.Password;
                var user = ConnectionClass.connect.Users.FirstOrDefault(x => x.Login == login && x.Password == password);
            var role = user.RoleId;
            App.CurrentUser = user;
            
            switch (role)
            {
                case 1:
                    MessageBox.Show("Вы вошли как администратор");
                    App.Current.MainWindow.WindowState = WindowState.Maximized;
                    NavigationService.Navigate(new AdminPage(user));

                    break;
                case 2:
                    MessageBox.Show("Вы вошли как Менеджер\r\n");
                    App.Current.MainWindow.WindowState = WindowState.Maximized;
                    NavigationService.Navigate(new ManagerPage(user));
                    break;
                case 3:
                    MessageBox.Show("Вы вошли как Авторизованный клиент\r\n");

                    break;
            }
        }

        private void BtnAuthGuest_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
