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
using WpfDemoV3.DBModel;

namespace WpfDemoV3.Pages
{
    /// <summary>
    /// Логика взаимодействия для ManagerPage.xaml
    /// </summary>
    public partial class ManagerPage : Page
    {
        private Users CurrentUser;
        public ManagerPage(Users users)
        {
            InitializeComponent();
            CurrentUser = users;
            DataContext = CurrentUser;
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            NavigationService.Navigate(new AuthPage());
        }

        private void ProductListBtn_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Content = new TovarPage(CurrentUser);
        }

        private void OrderListBtn_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Content = new OrderPage(CurrentUser);
        }
    }
}
