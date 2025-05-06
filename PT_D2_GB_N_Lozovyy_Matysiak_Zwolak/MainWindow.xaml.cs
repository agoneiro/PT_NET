using System.Windows;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Media;
using System.Linq;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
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
            Employee ceo = EmployeeGenerator.GenerateCeoEmployee(subordinates, depth);
            
            EmployeeTreeView.ItemsSource = new ObservableCollection<Employee>{ ceo };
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
            var details = $"{indent}{emp.Name} (ID: {emp.Id}, Age: {emp.Age}, Salary: {emp.Salary})\n";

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

            item.ContextMenu = contextMenu;
        }
        
        private void CreateMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as MenuItem;
            if (menuItem == null) return;


            var contextMenu = menuItem.Parent as ContextMenu;
            if (contextMenu == null) return;


            var item = contextMenu.PlacementTarget as TreeViewItem;
            if (item == null) return;

            var employee = item.DataContext as Employee;
            if (employee == null) return;


            CreateWindow createWindow = new CreateWindow();


            bool? result = createWindow.ShowDialog();
            if (result == true)
            {
                Employee newEmployee = createWindow.CreatedEmployee;


                MessageBox.Show($"Utworzono: {newEmployee.Name} {newEmployee.Age}");

                employee.Subordinates.Add(newEmployee);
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

        private void ExitClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
