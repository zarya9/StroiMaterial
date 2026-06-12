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
    /// Логика взаимодействия для EditAddTovar.xaml
    /// </summary>
    public partial class EditAddTovar : Window
    {
        public Tovar _currentTovar;
        public EditAddTovar(Tovar tovar = null)
        {
            InitializeComponent();
            _currentTovar = tovar ?? new Tovar();
            this.DataContext = _currentTovar;
            LoadData();
        }

        private void LoadData()
        {
            CmbxCategory.ItemsSource = ConnectionClass.connect.Category.ToList();
            CmbxDeliver.ItemsSource = ConnectionClass.connect.Deliver.ToList();
            CmbxEdIzm.ItemsSource = ConnectionClass.connect.EdIzm.ToList();
            CmbxManufacturer.ItemsSource = ConnectionClass.connect.Manufacturer.ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
           
           if (_currentTovar.Count < 0)
            {
                MessageBox.Show("Ошибка", "Количество не может быть меньше нуля", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
           if (_currentTovar.Cost < 0)
            {
                MessageBox.Show("Ошибка", "Стоимость не может быть меньше нуля", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
           if (_currentTovar.Id != 0)
            {
                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Товар успешно изменен");
                this.Close();
            }
            else
            {
                ConnectionClass.connect.Tovar.Add(_currentTovar);
                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Товар успешно добавлен");
                this.Close();
            }

        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
