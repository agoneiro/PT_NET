using System;
using System.Collections.Generic;
using System.Windows;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Media;
using System.Linq;
using System.Collections.ObjectModel;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Debug.WriteLine("chuj");
        }
        private void version_Click(object sender, RoutedEventArgs e)
        {
            
            VersionWindow versionWindow = new VersionWindow();
            versionWindow.Show(); 
        }

        private void generate_data_Click(object sender, RoutedEventArgs e)

        {
            var sortingKind = SortingKind.None; 
            int subordinates = 3;
            int depth = 3;
            Employee ceo = EmployeeGenerator.GenerateCeoEmployee(sortingKind, subordinates, depth);
            employeeTreeView.ItemsSource = new ObservableCollection<Employee>{ ceo };
            Debug.WriteLine("Koniec generowania");
            
        }
        private void employeeTreeView_PreviewMouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            
            var clickedItem = GetTreeViewItemUnderMouse(e.OriginalSource as DependencyObject);

            if (clickedItem != null)
            {
                
                AssignContextMenuToTreeViewItems(clickedItem);
            }
        }

        
        private TreeViewItem GetTreeViewItemUnderMouse(DependencyObject originalSource)
        {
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
            createWindow.DataContext = employee;
            createWindow.Show();

            // TODO 

        }

        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as MenuItem;
            if (menuItem == null) return;


            var contextMenu = menuItem.Parent as ContextMenu;
            if (contextMenu == null) return;


            var item = contextMenu.PlacementTarget as TreeViewItem;
            if (item == null) return;

            var employee = item.DataContext as Employee;
            if (employee == null) return;

            Debug.WriteLine($"Chcemy usunac pracownika: {employee.Name}, {employee.Id} ");





            
            if (employeeTreeView.ItemsSource is ObservableCollection<Employee> rootEmployees)
            {

                Debug.WriteLine($"Weszlismi do IFa ");

               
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

        private void exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        
    }
}
