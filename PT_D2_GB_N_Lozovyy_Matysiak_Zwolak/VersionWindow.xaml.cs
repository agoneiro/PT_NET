using System.Reflection;
using System.Windows;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak;

/// <summary>
/// Logika interakcji dla klasy VersionWindow.xaml
/// </summary>
public partial class VersionWindow : Window
{
    public VersionWindow()
    {
        InitializeComponent();
        string version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "brak";
        VersionTextBlock.Text = $"Version: {version}";
    }
}