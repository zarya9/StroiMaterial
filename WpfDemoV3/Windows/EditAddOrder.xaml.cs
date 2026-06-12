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
using WpfDemoV3.Classes;
using WpfDemoV3.DBModel;

namespace WpfDemoV3.Windows
{
    /// <summary>
    /// Логика взаимодействия для EditAddOrder.xaml
    /// </summary>
    public partial class EditAddOrder : Window
    {
        private Order CurrentOrder;
        public EditAddOrder(Order order = null)
        {
            InitializeComponent();
            CurrentOrder = order ?? new Order();
            if (order == null)
            {
                CurrentOrder.DateOrder = DateTime.Now;
                CurrentOrder.DateDeliver= DateTime.Now;
            }
            DgTovar.ItemsSource = ConnectionClass.connect.Tovar.ToList();
            DgOrders.ItemsSource = CurrentOrder.OrderTovar.ToList();
            CmbxClient.ItemsSource = ConnectionClass.connect.Users.Where(x => x.RoleId == 3).ToList();
            CmbxPVZ.ItemsSource = ConnectionClass.connect.PunktVidachi.ToList();
            CmbxOrderStatus .ItemsSource = ConnectionClass.connect.OrderStatus.ToList();
            
            this.DataContext = CurrentOrder;
        }

        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            if(CurrentOrder.Id == 0)
            {
                CurrentOrder.Articul = "пробный артикул";
                //CurrentOrder.StatusId = ((OrderStatus)CmbxOrderStatus.SelectedItem).Id;
                //CurrentOrder.UserId = ((Users)CmbxClient.SelectedItem).Id;
                //CurrentOrder.PunktVidachiId = ((PunktVidachi)CmbxPVZ.SelectedItem).Id;
                //CurrentOrder.DateOrder = DpOrderDate.SelectedDate.Value;
                //CurrentOrder.DateDeliver = DpGiveDate.SelectedDate.Value;

                ConnectionClass.connect.Order.Add(CurrentOrder);
                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Заказ добавлен");
                Refresh();

            }
            else
            {
                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Заказ изменен");
                Refresh();
            }
        }

        private void Refresh()
        {
            DgTovar.ItemsSource = null;
            DgTovar.ItemsSource = ConnectionClass.connect.Tovar.ToList();
            DgOrders.ItemsSource = null;
            DgOrders.ItemsSource = ConnectionClass.connect.OrderTovar.ToList();
        }

        private void DgTovar_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if(DgTovar.SelectedItem is Tovar selected)
            {
                CurrentOrder.OrderTovar.Add(new OrderTovar() { OrderId = CurrentOrder.Id, Order = CurrentOrder, Tovar = selected, Count = 1 });
                DgTovar.ItemsSource = null;
                DgTovar.ItemsSource = ConnectionClass.connect.Tovar.ToList();
            }
        }

        private void DgOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DgOrders.SelectedItem is OrderTovar selected)
            {
                CurrentOrder.OrderTovar.Remove(selected);
                DgOrders.ItemsSource = null;
                DgOrders.ItemsSource = ConnectionClass.connect.OrderTovar.ToList();
            }
        }
    }
}
