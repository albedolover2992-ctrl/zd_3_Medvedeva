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

using классы_2._0;

namespace wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void Update()  // Обновление списка
        {
            Grid.Items.Clear();
            foreach (var item in Cars.cars)
            {
                Grid.Items.Add(item);
            }
        }


        private void Add_Click(object sender, RoutedEventArgs e)  // Добавление объекта в лист
        {
            if (!string.IsNullOrWhiteSpace(Name_text.Text))
            {
                if (int.TryParse(Number_text.Text, out int number))
                {
                    if (number > 0)
                    {
                        if (double.TryParse(Mileage_text.Text, out double mileage))
                        {
                            if (mileage > 0)
                            {
                                if (double.TryParse(Consumption_text.Text, out double consumption))
                                {
                                    if (consumption > 0)
                                    {
                                        if (int.TryParse(Date_text.Text, out int date))
                                            if (date >= 1980 && date <= 2026)
                                            {
                                                Cars.Add_car(date, mileage, consumption, Name_text.Text, number);
                                                Update();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }


        private void Delete_index_Click(object sender, RoutedEventArgs e)  // Удаление объекта по индексу
        {
            if (int.TryParse(Index_text.Text, out int index))
            {
                if (index> 0 && index < Cars.cars.Count)
                {
                    Cars.Delete_car(index);
                    Update();
                }
                else
                {
                    MessageBox.Show("Индекс выходит за рамки списка");
                }
            }
            else
            {
                MessageBox.Show("Индекс должен быть целым числом");
            }
        }

        private void Delete_object_Click(object sender, RoutedEventArgs e)  // Удаление объекта по тому, какой выделен в списке
        {
            if (Grid.SelectedItem != null)
            {
                Cars.Delete_car((Cars)Grid.SelectedItem);
                Update();
            }
            else
            {
                MessageBox.Show("Выделите объект");
            }
        }

        private void info_Click(object sender, RoutedEventArgs e)
        {
            if (Grid.SelectedItem != null)
            {
                Info_text.Text = ((Cars)Grid.SelectedItem).info();
            }
            else
            {
                MessageBox.Show("Выделите объект");
            }
        }
    }
}
