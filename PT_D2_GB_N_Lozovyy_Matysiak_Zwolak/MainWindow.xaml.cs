using System.Windows;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Media;
using System.Linq;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Generic;
using System;
using System.Windows.Data;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        private DataService _dataService = new DataService();
        
        private string _employeeDetails = "";
        public string EmployeeDetails
        {
            get => _employeeDetails;
            set
            {
                _employeeDetails = value;
                OnPropertyChanged(nameof(EmployeeDetails));
            }
        }

        private ObservableCollection<Employee> _employees = new ObservableCollection<Employee>();
        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            set
            {
                _employees = value;
                OnPropertyChanged(nameof(Employees));
                FlatEmployees = new ObservableCollection<Employee>(Flatten(Employees.ToList()));
                EmployeeDetails = SelectedEmployee != null ? GetEmployeeDetails(SelectedEmployee) : "";
            }
        }
        
        private ObservableCollection<Employee> _flatEmployees = new ObservableCollection<Employee>();
        public ObservableCollection<Employee> FlatEmployees
        {
            get => _flatEmployees;
            set
            {
                _flatEmployees = value;
                OnPropertyChanged(nameof(FlatEmployees));
                FlatEmployeesChanges();
                EmployeeDetails = SelectedEmployee != null ? GetEmployeeDetails(SelectedEmployee) : "";
            }
        }
        
        private Employee? _selectedEmployee;
        public Employee? SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged(nameof(SelectedEmployee));
                EmployeeDetails = value != null ? GetEmployeeDetails(value) : "";
            }
        }

        private ICollectionView _flatEmployeesView;
        
        public MainWindow()
        {
            InitializeComponent();
            Employees = new ObservableCollection<Employee>();
            _flatEmployeesView = CollectionViewSource.GetDefaultView(FlatEmployees);
            EmployeeDataGrid.ItemsSource = _flatEmployeesView;
            DataContext = this;
        }

        private void FlatEmployeesChanges()
        {
            FlatEmployees.CollectionChanged += (sender, e) =>
            {
                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
                {
                    foreach (Employee emp in e.NewItems!)
                    {
                        if (!EmployeeExists(emp.Id, Employees))
                        {
                            Employees.Add(emp);
                        }
                    }
                }
                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
                {
                    foreach (Employee emp in e.OldItems!)
                    {
                        if (Employees.Contains(emp))
                        {
                            Employees.Remove(emp);
                        }
                        else
                        {
                            foreach (var root in Employees)
                            {
                                if (EmployeeGenerator.RemoveEmployeeById(root, emp.Id))
                                {
                                    break;
                                }
                            }
                        }
                    }
                }
                
                OnPropertyChanged(nameof(Employees));
                OnPropertyChanged(nameof(FlatEmployees));
            };
        }
        
        private bool EmployeeExists(int id, IEnumerable<Employee> list)
        {
            foreach (var emp in list)
            {
                if (emp.Id == id)
                    return true;

                if (EmployeeExists(id, emp.Subordinates))
                    return true;
            }
            return false;
        }

        
        private void GenerateDataClick(object sender, RoutedEventArgs e)
        {
            Employees.Clear();
            int subordinates = 3;
            int depth = 3;
            
            List<Employee> ceos = new List<Employee>();
            for (int i = 0; i < 5; i++)
            {
                ceos.Add(EmployeeGenerator.GenerateCeoEmployee(subordinates, depth));
            }
            
            foreach (var ceo in ceos)
            {
                Employees.Add(ceo);
            }

            FlatEmployees = new ObservableCollection<Employee>(Flatten(Employees));
            _flatEmployeesView = CollectionViewSource.GetDefaultView(FlatEmployees);
            EmployeeDataGrid.ItemsSource = _flatEmployeesView;

        }
        
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = SearchTextBox.Text.ToLower();
            
            _flatEmployeesView.Filter = emp =>
            {
                if (emp is Employee employee)
                {
                    return string.IsNullOrEmpty(query) || employee.Name.ToLower().Contains(query);
                }
                return false;
            };

            _flatEmployeesView.Refresh();
        }
        
        private void EmployeeTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is Employee emp)
            {
                SelectedEmployee = emp;
                EmployeeDetails = GetEmployeeDetails(emp);
            }
            else
            {
                SelectedEmployee = null;
                EmployeeDetails = "";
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
            if (!Employees.Any())
            {
                Console.WriteLine("Lista pracowników jest pusta.");
                TextBlockResults.Text = "Lista pracowników jest pusta.\n";
                return;
            }

            _lastProjectionResult = FlatEmployees.ToList()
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
            _dataService.SerializeToXml(Employees.ToList(), path);
        }

        private void UniqueValues_Click(object sender, RoutedEventArgs e)
        {
            string path = "data.xml";
            string xpath = "//Age[not(. = preceding::Age) and not(. = following::Age)]/parent::Employee\n";

            TextBlockResults.Text = _dataService.GetUniqueValuesFromXml(path, xpath);
        }

        private void Deserialize_Click(object sender, RoutedEventArgs e)
        {
            string path = "data.xml";
            var deserializedList = _dataService.DeserializeFromXml(path);
            
            if (deserializedList.Any())
            {
                Employees.Clear();
                foreach (var emp in deserializedList)
                {
                    Employees.Add(emp);
                }
            }
            else
            {
                Employees.Clear();
            }
            
            FlatEmployees = new ObservableCollection<Employee>(Flatten(Employees));
            _flatEmployeesView = CollectionViewSource.GetDefaultView(FlatEmployees);
            EmployeeDataGrid.ItemsSource = _flatEmployeesView;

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
                    EmployeeDetails = GetEmployeeDetails(SelectedEmployee);
                }
                
                FlatEmployees = new ObservableCollection<Employee>(Flatten(Employees));
                _flatEmployeesView = CollectionViewSource.GetDefaultView(FlatEmployees);
                EmployeeDataGrid.ItemsSource = _flatEmployeesView;
            }
        }

        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeTreeView.SelectedItem is not Employee employee)
                return;
            
            Debug.WriteLine($"Usuwanie: {employee.Name}, ID: {employee.Id}");
            
            if (Employees.Contains(employee))
            {
                Employees.Remove(employee);
                Debug.WriteLine($"Usunięto pracownika: {employee.Name}, {employee.Id} ");
                FlatEmployees = new ObservableCollection<Employee>(Flatten(Employees));
                _flatEmployeesView = CollectionViewSource.GetDefaultView(FlatEmployees);
                EmployeeDataGrid.ItemsSource = _flatEmployeesView;

                return;
            }

            foreach (var root in Employees)
            {
                if (EmployeeGenerator.RemoveEmployeeById(root, employee.Id))
                {
                    Debug.WriteLine($"Usunięto podwładnego: {employee.Name}, {employee.Id}");
                    break;
                }
            }
            
            FlatEmployees = new ObservableCollection<Employee>(Flatten(Employees));
            _flatEmployeesView = CollectionViewSource.GetDefaultView(FlatEmployees);
            EmployeeDataGrid.ItemsSource = _flatEmployeesView;

        }

        private void GenerateXhtmlClick(object sender, RoutedEventArgs e)
        {
            if (!Employees.Any())
            {
                MessageBox.Show("Najpierw wygeneruj dane!");
                return;
            }

            string path = "employees.xhtml"; ;
            _dataService.GenerateXhtmlTable(FlatEmployees.ToList(), path);
            
            try
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie udało się otworzyć pliku XHTML: {ex.Message}");
            }
            
            FlatEmployees = new ObservableCollection<Employee>(Flatten(Employees));
            EmployeeDataGrid.ItemsSource = FlatEmployees;
        }

        private void VersionClick(object sender, RoutedEventArgs e)
        {
            VersionWindow versionWindow = new VersionWindow();
            versionWindow.Show(); 
        }
        
        private void ExitClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void TestSortingClick(object sender, RoutedEventArgs e)
        {
            if (!FlatEmployees.Any())
            {
                Console.WriteLine("Brak danych do sortowania.");
                return;
            }

           // robimy sortable zeby dalo sie sortowac
            var sortable = new SortableCollection<Employee>();
            foreach (var emp in FlatEmployees)
                sortable.Add(emp);

            try
            {
                //sortowanie po wieku
                sortable.SortBy<int>("Age");

                // wyniki narazie w konsoli
                Console.WriteLine("Pracownicy posortowani po wieku:");
                foreach (var emp in sortable)
                {
                    Console.WriteLine($"ID: {emp.Id}, Imię: {emp.Name}, Wiek: {emp.Age}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd podczas sortowania: {ex.Message}");
            }
        }

        private void TestSearchClick(object sender, RoutedEventArgs e) {
            if (!FlatEmployees.Any())
            {
                Console.WriteLine("Brak danych do wyszukiwania.");
                return;
            }

            string query = Microsoft.VisualBasic.Interaction.InputBox(
                "Podaj wiek (liczba) lub fragment imienia:",
                "Test wyszukiwania", "");

            if (string.IsNullOrWhiteSpace(query))
            {
                Console.WriteLine("Pusta fraza.");
                return;
            }

            var results = new List<Employee>();

            if (int.TryParse(query, out int age))
            {
                //int 
                results = FlatEmployees.Where(emp => emp.Age == age).ToList();
                Console.WriteLine($"Wyniki dla wieku = {age}:");
            }
            else
            {
                // string
                results = FlatEmployees.Where(emp => emp.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
                Console.WriteLine($"Wyniki dla imienia zawierającego \"{query}\":");
            }

            foreach (var emp in results)
            {
                Console.WriteLine($"ID: {emp.Id}, Imię: {emp.Name}, Wiek: {emp.Age}, Zespół: {emp.Metric.Team}");
            }

            if (!results.Any())
            {
                Console.WriteLine("Brak wyników.");
            }
        }
    }
}
