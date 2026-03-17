using LolCLI_V3;
using LolCLI_V3.Models;
using System.IO;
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

namespace LolWPF_V3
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

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            cbxAdatok.SelectedIndex = -1;
            dgrAdatok.ItemsSource = Program.hosok;
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            string fileName = null;
            if(cbxAdatok.SelectedValue != null)
            {
                fileName = cbxAdatok.SelectedValue.ToString() + ".txt";
            }
            else
            {
                fileName = "teljes.txt";
            }
                try
                {
                    using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
                    {
                        foreach (var item in dgrAdatok.Items)
                        {
                            if (item is Hos hos)
                            {
                                sw.WriteLine($"{hos.Name};{hos.Armor}");
                            }
                        }
                    }
                    MessageBox.Show("Sikeres mentés");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hiba történt a mentés során: {ex.Message}");
                }

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvas();
            dgrAdatok.ItemsSource = Program.hosok;
            cbxAdatok.Items.Add("Fighter");
            cbxAdatok.Items.Add("Mage");
            cbxAdatok.Items.Add("Assassin");
            cbxAdatok.Items.Add("Tank");
            cbxAdatok.Items.Add("Marksman");
            cbxAdatok.Items.Add("Support");
        }

        private void cbxAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (cbxAdatok.SelectedValue)
            {
                case "Fighter":
                    dgrAdatok.ItemsSource = Program.hosok.Where(h => h.Category == "Fighter");
                    break;
                case "Mage":
                    dgrAdatok.ItemsSource = Program.hosok.Where(h => h.Category == "Mage");
                    break;
                case "Assassin":
                    dgrAdatok.ItemsSource = Program.hosok.Where(h => h.Category == "Assassin");
                    break;
                case "Tank":
                    dgrAdatok.ItemsSource = Program.hosok.Where(h => h.Category == "Tank");
                    break;
                case "Marksman":
                    dgrAdatok.ItemsSource = Program.hosok.Where(h => h.Category == "Marksman");
                    break;
                case "Support":
                    dgrAdatok.ItemsSource = Program.hosok.Where(h => h.Category == "Support");
                    break;
            }
        }
    }
}