using System.Windows;

namespace BarsonarAdmin
{
	public partial class NewsEditor : Window
	{
		public News CurrentNews { get; set; }

		public NewsEditor(News n)
		{
			InitializeComponent();
			CurrentNews = n ?? new News();
			DataContext = CurrentNews;
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = true;
		}
	}
}