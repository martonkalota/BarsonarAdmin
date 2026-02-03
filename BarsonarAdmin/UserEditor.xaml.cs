using BarsonarAdmin.Models;
using System.Windows;

namespace BarsonarAdmin
{
	public partial class UserEditor : Window
	{
		public User CurrentUser { get; set; }

		public UserEditor(User u)
		{
			InitializeComponent();
			// Ha null-t kapunk (új hozzáadása), létrehozunk egy új példányt
			CurrentUser = u ?? new User();
			DataContext = CurrentUser;
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			// A DialogResult = true jelzi a főablaknak, hogy a mentés gombra kattintottak
			DialogResult = true;
		}
	}
}