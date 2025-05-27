using PT_D2_GB_N_Lozovyy_Matysiak_Zwolak.theards;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// Logika interakcji dla klasy MultiThredingWindow.xaml
    /// </summary>
    public partial class MultiThredingWindow : Window
    {
        public MultiThredingWindow()
        {
            InitializeComponent();
        }

        private async void StartCalculation_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(ThreadCountTextBox.Text, out int threadCount) || threadCount <= 0)
            {
                MessageBox.Show("Podaj poprawną liczbę wątków.");
                return;
            }

            int subordinates = 100;
            int depth = 3;
            var ceo = EmployeeGenerator.GenerateCeoEmployee(subordinates, depth);
            var stopwatch = Stopwatch.StartNew();
            
            var progress = new Progress<int>(value =>
            {
                ProgressBar.Value = value;
                ProgressLabel.Content = $"{value}%";
            });

            ResultMonteCarlo result;
            string implementationType = ((ComboBoxItem)ImplementationComboBox.SelectedItem).Content.ToString();

            if (implementationType == "Task Parallel")
            {
                var runner = new MonteCarloTaskRunner();
                result = await runner.RunAsync(ceo, threadCount, progress);
            }
            else if (implementationType == "Async-Await")
            {
                var runner = new MonteCarloAsyncRunner();
                result = await runner.RunAsync(ceo, threadCount, progress);
            }
            else if(implementationType == "Background Worker")
            {
                var runner = new MonteCarloBackgroundWorker();
                result = await runner.RunAsync(ceo, threadCount, progress);
            }
            else
            {
                var runner = new MonteCarloDelegateRunner();
                result = await runner.RunAsync(ceo,  threadCount, progress);
            }

            stopwatch.Stop();

            var displayList = result.GetResults()
                .Select(kv => new
                {
                    Name = kv.Key.Name,
                    Salary = kv.Value
                })
                .ToList();

            ResultsListView.ItemsSource = displayList;
            TimeLabel.Content = $"Czas obliczeń ({implementationType}): {stopwatch.Elapsed.TotalSeconds:F2} s";

           
            ProgressBar.Value = 100;
            ProgressLabel.Content = "100%";
        }


    }
}
