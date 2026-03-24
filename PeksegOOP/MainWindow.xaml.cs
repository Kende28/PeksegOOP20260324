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

namespace PeksegOOP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<IArlap> lista;
        public MainWindow()
        {
            InitializeComponent();
            Betoltes();
        }

        private void Betoltes()
        {
            Adatbazis a = new Adatbazis();
            lista = a.Betolt();
            dgAdatok.ItemsSource = lista.Select(x => new
			{
				Tipus = x.GetType().Name,
				Ar = x.MennyibeKerul(),
				Mennyiseg = x is Peksutemeny p ? p.Mennyiseg : (double?)null,
				Alapar = x is Peksutemeny p2 ? p2.Alapar : (double?)null,
				HabosE = x is Kave k ? k.HabosE : (bool?)null
			}).ToList();
		}

		private void PogacsaGomb_Click(object sender, RoutedEventArgs e)
		{

		}

		private void KaveGomb_Click(object sender, RoutedEventArgs e)
		{
            UjKave ujkave = new UjKave();
            ujkave.Show();
		}
	}
}