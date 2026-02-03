using BarsonarAdmin.Models;
using System.Windows;

namespace BarsonarAdmin
{
	public partial class PhotoEditor : Window
	{
		public Photo CurrentPhoto { get; set; }

		public PhotoEditor(Photo p)
		{
			InitializeComponent();
			CurrentPhoto = p ?? new Photo();
			DataContext = CurrentPhoto;
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = true;
		}
	}
}