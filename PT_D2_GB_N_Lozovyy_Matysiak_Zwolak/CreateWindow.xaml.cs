using System.Windows;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    /// <summary>
    /// Logika interakcji dla klasy CreateWindow.xaml
    /// </summary>
    public partial class CreateWindow : Window
    {
        public Employee? CreatedEmployee { get; set; }
        
        public CreateWindow()
        {
            InitializeComponent();
            CreatedEmployee = null;
        }
        
        private bool TryCreateEmployee(out Employee? employee)
        {
            employee = null;
            string name = NameBox.Text;
            string ageText = AgeBox.Text;
            string salaryText = SalaryBox.Text;
            
            if (name == "")
            {
                MessageBox.Show("Name cannot be empty");
                return false;
            }
            
            if (!int.TryParse(ageText, out int age) || age <= 0)
            {
                MessageBox.Show("Wrong age");
                return false;
            }

            if (!double.TryParse(salaryText, out double salary) || salary < 0)
            {
                MessageBox.Show("Wrong salary");
                return false;
            }
            
            employee = new Employee(name, age, salary);
            return true;
        }
        
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryCreateEmployee(out Employee? employee))
            {
                if (employee == null)
                {
                    return;
                }
                MessageBox.Show($"Created employee: {employee.Name}, id: {employee.Id} age: {employee.Age}, salary: {employee.Salary}");
                CreatedEmployee = employee;
                DialogResult = true;
            }
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            Employee emp = EmployeeGenerator.RandomEmployee();
            NameBox.Text = emp.Name;
            AgeBox.Text = emp.Age.ToString();
            SalaryBox.Text = emp.Salary.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
