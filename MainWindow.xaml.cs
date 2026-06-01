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

namespace prakt16_1_trifonov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private List<Student> student = new List<Student>();

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (!string.IsNullOrEmpty(input) && group.SelectedIndex != -1)
            {
                if (!student.Any(s => s.Name.ToLower() == input.ToLower()))
                {
                    student.Add(new Student { Name = input.ToUpper(), Group = $"{group.Text}" });
                    datagrid.ItemsSource = null;
                    datagrid.ItemsSource = student;
                    txtInput.Clear();
                    group.SelectedItem = null;
                }
                else
                {
                    MessageBox.Show("Такой студент уже есть!");
                }
            }
            else
            {
                MessageBox.Show("Введите данные!");
            }
        }
        private void SortByName()
        {
            student = student.OrderBy(s => s.Name).ToList();
        }
        private void SortByGroup()
        {
            student = student.OrderBy(s => s.Group).ToList();
        }
        private void Delete_lst(object sender, RoutedEventArgs e)
        {
            student.Clear();
            datagrid.ItemsSource = null;
            datagrid.ItemsSource = student;
        }

        private void Delete_stud(object sender, RoutedEventArgs e)
        {
            if (datagrid.SelectedItem != null)
            {
                Student selected = (Student)datagrid.SelectedItem;
                student.Remove(selected);
                datagrid.ItemsSource = null;
                datagrid.ItemsSource = student;
                MessageBox.Show("Студент удален!");
            }
            else
            {
                MessageBox.Show("Выберите студента!");
            }
        }

        private void Sort_Name(object sender, RoutedEventArgs e)
        {
            SortByName();
            datagrid.ItemsSource = student;
        }

        private void Sort_Group(object sender, RoutedEventArgs e)
        {
            SortByGroup();
            datagrid.ItemsSource = student;
        }

        private void Filtr_group(object sender, RoutedEventArgs e)
        {
            list_f.Items.Clear();

            if (group2.SelectedIndex >= 0 && group2.SelectedItem != null)
            {
                if (group2.Text == "Все группы" || string.IsNullOrEmpty(group2.Text))
                {
                    for (int i = 0; i < student.Count; i++)
                    {
                        list_f.Items.Add(student[i].Name);
                    }
                }
                else
                {
                    List<Student> filtrstud = student.Where(s => s.Group == group2.Text).ToList();
                    for (int i = 0; i < filtrstud.Count; i++)
                    {
                        list_f.Items.Add(filtrstud[i].Name);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите группу для фильтрации!");
            }
        }

    }
}
