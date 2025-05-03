using System;
using System.Collections.Generic;
using System.Windows;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Media;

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
            int subordinates = 100;
            int depth = 3;
            Employee ceo = EmployeeGenerator.GenerateCeoEmployee(sortingKind, subordinates, depth);
            
            employeeTreeView.ItemsSource = new List<Employee> { ceo };
            Debug.WriteLine("Koniec generowania");
            
        }
        private void employeeTreeView_PreviewMouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            
            var clickedItem = GetTreeViewItemUnderMouse(e.OriginalSource as DependencyObject);

            if (clickedItem != null)
            {
                // Przypisujemy kontekstowe menu
                AssignContextMenuToTreeViewItems(clickedItem);
            }
        }

        // Funkcja pomocnicza, która przechodzi przez drzewo wizualne i znajduje TreeViewItem
        private TreeViewItem GetTreeViewItemUnderMouse(DependencyObject originalSource)
        {
            while (originalSource != null && !(originalSource is TreeViewItem))
            {
                originalSource = VisualTreeHelper.GetParent(originalSource);
            }

            return originalSource as TreeViewItem;
        }

        // Funkcja przypisująca menu kontekstowe do TreeViewItem
        private void AssignContextMenuToTreeViewItems(TreeViewItem item)
        {
            // Tworzymy menu kontekstowe
            ContextMenu contextMenu = new ContextMenu();

            // Tworzymy opcję Delete
            MenuItem deleteMenuItem = new MenuItem { Header = "Delete" };
            deleteMenuItem.Click += DeleteMenuItem_Click; // Możesz zaimplementować usuwanie elementu

            // Dodajemy opcję do menu
            contextMenu.Items.Add(deleteMenuItem);

            // Przypisujemy menu do elementu
            item.ContextMenu = contextMenu;
        }

        // Event handler dla kliknięcia "Delete"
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

            Debug.WriteLine($"Usunięto pracownika: {employee.Name}");

            
            if (employeeTreeView.ItemsSource is List<Employee> employees)
            {
                employees.Remove(employee);
                employeeTreeView.ItemsSource = null;
                employeeTreeView.ItemsSource = employees;
            }
        }


        private void exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        
    }
}
