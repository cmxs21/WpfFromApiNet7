using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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

namespace WpfFromApi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            fillDataGrid();
        }

        async void fillDataGrid()
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage responseMessage = await client.GetAsync("http://localhost:5294/api/departments");

                if (responseMessage.IsSuccessStatusCode)
                {
                    var jString = await responseMessage.Content.ReadAsStringAsync();

                    List<Department> listDepartments = JsonConvert.DeserializeObject<List<Department>>(jString);

                    gridDepartment.ItemsSource = listDepartments;

                    //MessageBox.Show("Success.");
                }
                else
                {
                    MessageBox.Show("API Error.");
                }
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            DepartmentPage page = new DepartmentPage();
            this.Visibility = Visibility.Hidden;
            page.ShowDialog();
            fillDataGrid();
            this.Visibility = Visibility.Visible;
        }

        Department department = new Department(); //Department instance out of click.

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (department == null)
            {
                MessageBox.Show("Select a department from list.");
            }
            else
            {
                DepartmentPage page = new DepartmentPage();

                this.Visibility = Visibility.Hidden;

                page.department = department;
                page.ShowDialog();

                this.Visibility = Visibility.Visible;
                
                fillDataGrid();
            }
        }

        private void gridDepartment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            department = (Department)gridDepartment.SelectedItem;
        }

        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (department == null)
            {
                MessageBox.Show("Select a department from list.");
            }
            else
            {
                //User confirm for delete action.
                if (MessageBox.Show("Are you sure to delete?", "Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    using (HttpClient client = new HttpClient())
                    {
                        HttpResponseMessage responseMessage = await client.DeleteAsync("http://localhost:5294/api/departments/" + department.DepartmentId);

                        if (responseMessage.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Department deleted.");
                            fillDataGrid();
                        }
                        else
                        {
                            MessageBox.Show("Not found");
                        }
                    }
                }
            }
        }
    }
}
