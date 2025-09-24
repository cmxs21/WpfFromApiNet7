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
using System.Windows.Shapes;

namespace WpfFromApi
{
    /// <summary>
    /// Interaction logic for DepartmentPage.xaml
    /// </summary>
    public partial class DepartmentPage : Window
    {
        public DepartmentPage()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public Department department;//public Department instance to send value from here.

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtDepartmentName.Text.Trim() == "")
            {
                MessageBox.Show("Please fill the department name.");
            }
            else
            {
                if (department != null)
                {
                    //Update department. 
                    using (HttpClient client = new HttpClient())
                    {
                        department.DepartmentName = txtDepartmentName.Text;

                        var jDepartment = JsonConvert.SerializeObject(department);

                        StringContent content = new StringContent(jDepartment, Encoding.UTF8, "application/json");
                        HttpResponseMessage responseMessage = await client.PutAsync("http://localhost:5294/api/departments", content);

                        if (responseMessage.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Department was updated.");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("API error");
                        }
                    }
                }
                else
                {
                    //New department.
                    Department department = new Department();
                    department.DepartmentName = txtDepartmentName.Text;

                    HttpClient client = new HttpClient();

                    var jDepartment = JsonConvert.SerializeObject(department);

                    StringContent content = new StringContent(jDepartment, Encoding.UTF8, "application/json");

                    HttpResponseMessage responseMessage = await client.PostAsync("http://localhost:5294/api/departments", content);

                    if (responseMessage.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Department added.");
                        txtDepartmentName.Clear();
                    }
                    else
                    {
                        MessageBox.Show("API error");
                    }
                }
            }
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            if (department != null)
            {
                txtDepartmentName.Text = department.DepartmentName;
            }
        }
    }
}
