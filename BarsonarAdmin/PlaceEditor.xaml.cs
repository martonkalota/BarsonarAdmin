using System.Windows;

namespace BarsonarAdmin
{
	public partial class PlaceEditor : Window
	{
		public Place CurrentPlace { get; set; }
		public PlaceEditor(Place p)
		{
			InitializeComponent();
			CurrentPlace = p ?? new Place();
			DataContext = CurrentPlace;
		}
		private void Save_Click(object sender, RoutedEventArgs e) { DialogResult = true; }
	}
}