using System.Windows;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Media;
using System.Linq;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Generic;
using System;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private DataService _dataService = new DataService();
        private List<Employee> _employeeList = new List<Employee>();
        private List<Employee> _flattenList = new List<Employee>();
        
        private Employee? _selectedEmployee;
        public Employee? SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged(nameof(SelectedEmployee));
            }
        }
        
        public MainWindow()
        {
            InitializeComponent();
            
        }
        
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        private void VersionClick(object sender, RoutedEventArgs e)
        {
            VersionWindow versionWindow = new VersionWindow();
            versionWindow.Show(); 
        }
        
        private void GenerateDataClick(object sender, RoutedEventArgs e)
        {
            int subordinates = 3;
            int depth = 3;
            
            List<Employee> ceos = new List<Employee>();
            for (int i = 0; i < 1; i++)
            {
                ceos.Add(EmployeeGenerator.GenerateCeoEmployee(subordinates, depth));
            }
            
            EmployeeTreeView.ItemsSource = new ObservableCollection<Employee>(ceos);
            _employeeList = ceos;
            _flattenList = Flatten(ceos);
        }
        
        private void EmployeeTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is Employee emp)
            {
                SelectedEmployee = emp;
                DataContext = this;
                TextBlockDetails.Text = GetEmployeeDetails(emp);
            }
            else
            {
                SelectedEmployee = null;
                DataContext = this;
                TextBlockDetails.Text = "";
            }
        }

        private string GetEmployeeDetails(Employee emp, string indent = "")
        {
            var details = $"{indent}{emp.Name} (ID: {emp.Id}, Age: {emp.Age}, Salary: {emp.Salary}, Rating: {emp.Metric.Rating} Team: {emp.Metric.Team}\n";

            foreach (var subordinate in emp.Subordinates)
            {
                details += GetEmployeeDetails(subordinate, indent + "  ");
            }

            return details;
        }
        
        private void EmployeeTreeView_PreviewMouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var originalSource = e.OriginalSource as DependencyObject;
            if (originalSource == null)
            {
                return;
            }
            var clickedItem = GetTreeViewItemUnderMouse(originalSource);
            if (clickedItem == null)
            {
                return;
            }
            
            AssignContextMenuToTreeViewItems(clickedItem);
        }
        
        private TreeViewItem? GetTreeViewItemUnderMouse(DependencyObject? originalSource)
        {
            if (originalSource == null)
            {
                return null;
            }
            
            while (originalSource != null && !(originalSource is TreeViewItem))
            {
                originalSource = VisualTreeHelper.GetParent(originalSource);
            }

            return originalSource as TreeViewItem;
        }
        
        private void AssignContextMenuToTreeViewItems(TreeViewItem item)
        {
            ContextMenu contextMenu = new ContextMenu();
            
            MenuItem deleteMenuItem = new MenuItem { Header = "Delete" };
            deleteMenuItem.Click += DeleteMenuItem_Click;
            contextMenu.Items.Add(deleteMenuItem);

            MenuItem createMenuItem = new MenuItem { Header = "Create" };
            createMenuItem.Click += CreateMenuItem_Click;
            contextMenu.Items.Add(createMenuItem);

            MenuItem query1 = new MenuItem { Header = "Query 1: Projection" };
            query1.Click += Query1_Click;
            contextMenu.Items.Add(query1);

            MenuItem query2 = new MenuItem { Header = "Query 2: Grouping" };
            query2.Click += Query2_Click;
            contextMenu.Items.Add(query2);
            
            MenuItem serialize = new MenuItem {Header = "Serialize"};
            serialize.Click += Serialize_Click;
            contextMenu.Items.Add(serialize);
            MenuItem deserialize = new MenuItem {Header = "Deserialize"};
            deserialize.Click += Deserialize_Click;
            contextMenu.Items.Add(deserialize);

            MenuItem uniqueValues = new MenuItem { Header = "Unique Values (XPath)" };
            uniqueValues.Click += UniqueValues_Click;
            contextMenu.Items.Add(uniqueValues);
            
            item.ContextMenu = contextMenu;
        }

        private List<dynamic>? _lastProjectionResult;

        private void Query1_Click(object sender, RoutedEventArgs e)
        {
            if (!_employeeList.Any())
            {
                Console.WriteLine("Lista pracowników jest pusta.");
                TextBlockResults.Text = "Lista pracowników jest pusta.\n";
                return;
            }

            _lastProjectionResult = _flattenList
                .Where(emp => emp.Id % 2 == 1)
                .Select(emp => new
                {
                    SUM_OF = emp.Metric.Rating + emp.Metric.PerformanceScore,
                    UPPERCASE = emp.Metric.Team.ToString().ToUpper()
                })
                .Cast<dynamic>() 
                .ToList();

            Console.WriteLine("Query 1 Results:");
            TextBlockResults.Text = "Query 1 Results:\n";
            foreach (var item in _lastProjectionResult)
            {
                Console.WriteLine($"SUM_OF: {item.SUM_OF:F2}, UPPERCASE: {item.UPPERCASE}");
                TextBlockResults.Text += $"SUM_OF: {item.SUM_OF:F2}, UPPERCASE: {item.UPPERCASE}\n";
            }
        }

        private void Query2_Click(object sender, RoutedEventArgs e)
        {
            if (_lastProjectionResult == null)
            {
                Console.WriteLine("Brak danych z Query 1");
                TextBlockResults.Text =  "Brak danych z Query 1";
                return;
            }

            var grouped = _lastProjectionResult
                .GroupBy(item => (string)item.UPPERCASE)
                .Select(group => new
                {
                    Team = group.Key,
                    Average = group.Average(g => (double)g.SUM_OF)
                });

            Console.WriteLine("Query 2 Grouping:");
            TextBlockResults.Text = "Query 2 Grouping:";
            foreach (var group in grouped)
            {
                Console.WriteLine($"Team: {group.Team}, Avg SUM_OF: {group.Average:F2}");
                TextBlockResults.Text += $"Team: {group.Team}, Avg SUM_OF: {group.Average:F2}\n";
            }
        }
        
        private List<Employee> Flatten(IEnumerable<Employee> employees)
        {
            var result = new List<Employee>();
            foreach (var emp in employees)
            {
                result.Add(emp);
                result.AddRange(Flatten(emp.Subordinates));
            }
            return result;
        }

        private void Serialize_Click(object sender, RoutedEventArgs e)
        {
            string path = "data.xml";
            _dataService.SerializeToXml(_employeeList, path);
        }

        private void UniqueValues_Click(object sender, RoutedEventArgs e)
        {
            string path = "data.xml";
        //    string xpath = "//Age[not(. = preceding::Age) and not(. = following::Age)]";
            string xpath = "//Age[not(. = preceding::Age) and not(. = following::Age)]/parent::Employee\n";

            TextBlockResults.Text = _dataService.GetUniqueValuesFromXml(path, xpath);
        }

        private void Deserialize_Click(object sender, RoutedEventArgs e)
        {
            string path = "data.xml";
            _employeeList = _dataService.DeserializeFromXml(path);
            
            if (_employeeList.Any())
            {
                EmployeeTreeView.ItemsSource = new ObservableCollection<Employee>(_employeeList);
                _flattenList = Flatten(_employeeList);
            }
            else
            {
                EmployeeTreeView.ItemsSource = null;
            }
        }
        
        private void CreateMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeTreeView.SelectedItem is not Employee employee)
                return;

            CreateWindow createWindow = new CreateWindow();

            bool? result = createWindow.ShowDialog();
            if (result == true && createWindow.CreatedEmployee != null)
            {
                Employee newEmployee = createWindow.CreatedEmployee;
                employee.Subordinates.Add(newEmployee);
                
                if (SelectedEmployee != null)
                {
                    TextBlockDetails.Text = GetEmployeeDetails(SelectedEmployee);
                }
            }
        }

        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeTreeView.SelectedItem is not Employee employee)
                return;
            
            Debug.WriteLine($"Usuwanie: {employee.Name}, ID: {employee.Id}");
            
            if (EmployeeTreeView.ItemsSource is ObservableCollection<Employee> rootEmployees)
            {
                foreach (var root in rootEmployees.ToList()) 
                {
                    if (root.Id == employee.Id)
                    {
                        rootEmployees.Remove(root);
                        Debug.WriteLine($"Usunięto pracownika: {employee.Name}, {employee.Id} ");
                        break;
                    }

                    if (EmployeeGenerator.RemoveEmployeeById(root, employee.Id))
                    {
                        break;
                    }
                }
            }
        }

        private void GenerateXhtmlClick(object sender, RoutedEventArgs e)
        {
            if (!_employeeList.Any())
            {
                MessageBox.Show("Najpierw wygeneruj dane!");
                return;
            }

            string path = "employees.xhtml"; ;
            _dataService.GenerateXhtmlTable(_flattenList, path);
            
            try
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie udało się otworzyć pliku XHTML: {ex.Message}");
            }
        }

        private void ExitClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
