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
    /// Логика взаимодействия для TovarPage.xaml
    /// </summary>
    public partial class TovarPage : Page
    {
        private Users users;
        public TovarPage(Users users)
        {
            InitializeComponent();
            users = App.CurrentUser;
            var userRole = users.RoleId;
            switch (userRole)
            {
                case 1:
                    SPFind.Visibility = Visibility.Visible;
                    SPAddEdit.Visibility = Visibility.Visible;
                    break;
                case 2:
                    SPFind.Visibility = Visibility.Visible;
                    SPAddEdit.Visibility = Visibility.Hidden;
                    break;
                case 3:
                    SPFind.Visibility = Visibility.Hidden;
                    SPAddEdit.Visibility = Visibility.Hidden;
                    break;
            }
            LvTovar.ItemsSource = ConnectionClass.connect.Tovar.ToList();
            var categories = ConnectionClass.connect.Category.ToList();
            foreach(var cat in categories)
            {
                CmbxFilter.Items.Add(cat);
            }
            CmbxFilter.DisplayMemberPath = "Name";
            Refresh();
            this.users = users;
        }

        public void Refresh()
        {
            LvTovar.ItemsSource = null;
            LvTovar.ItemsSource = ConnectionClass.connect.Tovar.ToList();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var SerchedText = TxtSearch.Text.ToLower();
            LvTovar.ItemsSource = ConnectionClass.connect.Tovar.Where(x => x.Name.ToLower().Contains(TxtSearch.Text)|| x.Description.ToLower().Contains(TxtSearch.Text)).ToList();
        }

        

        private void CmbxFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbxFilter.SelectedItem is ComboBoxItem)
            {
                Refresh();
            }
            else if (CmbxFilter.SelectedItem is Category cat)
            {
                LvTovar.ItemsSource = ConnectionClass.connect.Tovar.Where(x => x.CategoryId == cat.Id).ToList();

            }

        }

        private void CmbxSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string SelectedSort = ((ComboBoxItem)CmbxSort.SelectedItem).Content.ToString();
            switch (SelectedSort)
            {
                case "Нет":
                    LvTovar.ItemsSource = ConnectionClass.connect.Tovar.ToList();
                    break;
                case "По убыванию":
                    LvTovar.ItemsSource = ConnectionClass.connect.Tovar.OrderByDescending(x => x.Cost).ToList();
                    break;
                case "По возрастанию":
                    LvTovar.ItemsSource = ConnectionClass.connect.Tovar.OrderBy(x => x.Cost).ToList();
                    break;

            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {

            var AddWindow = new EditAddTovar();
            AddWindow.ShowDialog();
            Refresh();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selecredTovar = LvTovar.SelectedItem as Tovar;

            ConnectionClass.connect.Tovar.Remove(selecredTovar);
            MessageBox.Show("Удален");
            ConnectionClass.connect.SaveChanges();
        }

        private void LvTovar_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var tovar = LvTovar.SelectedItem as Tovar;
            var EditWindow = new EditAddTovar(tovar);
            EditWindow.ShowDialog();
            Refresh();
        }
    }
}
