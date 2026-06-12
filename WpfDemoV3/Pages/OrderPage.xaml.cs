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
using WpfDemoV3.DBModel;
using WpfDemoV3.Windows;

namespace WpfDemoV3.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        private Users users;
        public OrderPage(Users users)
        {
            InitializeComponent();
            users = App.CurrentUser;
            var userRole = users.RoleId;
            switch (userRole)
            {
                case 1:
                    SPFind.Visibility = Visibility.Visible;
                    break;
                case 2:
                    SPFind.Visibility = Visibility.Hidden;
                    break;
                case 3:
                    SPFind.Visibility = Visibility.Hidden;
                    break;
            }
            LvOrders.ItemsSource = ConnectionClass.connect.Order.ToList();
        }

        private void LvOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var order = LvOrders.SelectedItem as DBModel.Order;

        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var AddWindow = new EditAddOrder();
            AddWindow.ShowDialog();
            Refresh();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var order = LvOrders.SelectedItem as DBModel.Order;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ для удаления");
                return;
            }
            else
            {
                if(MessageBoxResult.Yes == MessageBox.Show("Вы уверены?", "Удаление заказа", MessageBoxButton.YesNo))
                {
                    ConnectionClass.connect.Order.Remove(order);
                    ConnectionClass.connect.SaveChanges();
                    MessageBox.Show("Заказ удален");
                    Refresh();
                }
            }
        }

        public void Refresh()
        {
            LvOrders .ItemsSource = null;
            LvOrders.ItemsSource = ConnectionClass.connect.Order.ToList();
        }

        private void LvOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var order = LvOrders.SelectedItem as DBModel.Order;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ для редактирования");
                return;
            }
            else
            {
                var EditWindow = new EditAddOrder(order);
                EditWindow.ShowDialog();
                Refresh();
            }
        }
    }
}
