using System;
using System.Collections.Generic;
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

namespace PeksegOOP
{
	/// <summary>
	/// Interaction logic for UjKave.xaml
	/// </summary>
	public partial class UjKave : Window
	{
		public UjKave()
		{
			InitializeComponent();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			Adatbazis a = new Adatbazis();
			a.Felvesz(new Kave(CheckHabosE.IsChecked.Value), "Kave");
        }
    }
}
