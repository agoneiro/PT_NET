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

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    /// <summary>
    /// Logika interakcji dla klasy CreateWindow.xaml
    /// </summary>
    public partial class CreateWindow : Window
    {
        public Employee CreatedEmployee { get; set; }
        public CreateWindow()
        {
            InitializeComponent();
        }
        private bool TryCreateEmployee(out Employee employee)
        {
            employee = null;
            string name = NameBox.Text;
            string ageText = AgeBox.Text;
            string salaryText = SalaryBox.Text;
            if (name == "")
            {
                MessageBox.Show("Imię i nazwisko nie mogą być puste.");
                return false;
            }

            if (!double.TryParse(salaryText, out double salary) || salary < 0)
            {

                MessageBox.Show("Nieprawidłowe wynagrodzenie");
                return false;

            }
            if (!int.TryParse(ageText, out int age) || age < 0)
            {

                MessageBox.Show("Nieprawidłowy Wiek");
                return false;

            }
            employee = new Employee(name, age, salary);
            return true;
        }
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {


            if (TryCreateEmployee(out Employee employee))
            {

                MessageBox.Show($"Utworzono osobę: {employee.Name} wiek: {employee.Age}, wynagrodzenie: {employee.Salary}");
                CreatedEmployee = employee;
                this.DialogResult = true;

            }
            else
            {

            }

        }
    }
}
