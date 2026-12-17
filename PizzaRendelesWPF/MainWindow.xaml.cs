using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PizzaRendelesWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public class Pizza
        {
            public string Pizzaadatai { get; set; }
            public Pizza(string pizzaadatai)
            {
                Pizzaadatai = pizzaadatai;
            }
        }
        public List<Pizza> pizzák= new List<Pizza>();
        private void hozzaad(object sender, RoutedEventArgs e)
        {
            String tetel = "";
            if(m27.IsChecked == true)
                tetel +="27 cm-es pizza, ";
            else if (m32.IsChecked == true)
                tetel += "32 cm-es pizza, ";
            else if(m50.IsChecked == true)
                tetel += "50 cm-es pizza, ";
            else
                tetel += "Nincs méret kiválasztva, ";
            pizzák.Add(new Pizza( tetel));

            dataGrid.ItemsSource = pizzák;
            dataGrid.Items.Refresh();
        }
    }
}