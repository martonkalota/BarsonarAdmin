using BarsonarAdmin.Models;
using System;
using System.Linq;
using System.Windows;

namespace BarsonarAdmin
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
			LoadAllData();
		}

		private void LoadAllData()
		{
			LoadPlaces(null, null);
			LoadUsers(null, null);
			LoadComments(null, null);
			LoadNews(null, null);
			LoadPhotos(null, null);
		}

		// --- HELPSER METHOD FOR DELETE CONFIRMATION ---
		private bool ConfirmDelete() => MessageBox.Show("Biztosan törölni szeretnéd?", "Megerősítés", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

		// ================= USERS =================
		private void LoadUsers(object sender, RoutedEventArgs e) { using var db = new BarsonarContext(); dgUsers.ItemsSource = db.User.ToList(); }
		private void AddUser(object sender, RoutedEventArgs e) { var ed = new UserEditor(null); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.User.Add(ed.CurrentUser); db.SaveChanges(); LoadUsers(null, null); } }
		private void EditUser(object sender, RoutedEventArgs e) { if (dgUsers.SelectedItem is User s) { var ed = new UserEditor(s); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.User.Update(ed.CurrentUser); db.SaveChanges(); LoadUsers(null, null); } } }
		private void DeleteUser(object sender, RoutedEventArgs e) { if (dgUsers.SelectedItem is User s && ConfirmDelete()) { using var db = new BarsonarContext(); db.User.Remove(s); db.SaveChanges(); LoadUsers(null, null); } }

		// ================= COMMENTS =================
		private void LoadComments(object sender, RoutedEventArgs e) { using var db = new BarsonarContext(); dgComments.ItemsSource = db.Comment.ToList(); }
		private void AddComment(object sender, RoutedEventArgs e) { var ed = new CommentEditor(null); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.Comment.Add(ed.CurrentComment); db.SaveChanges(); LoadComments(null, null); } }
		private void EditComment(object sender, RoutedEventArgs e) { if (dgComments.SelectedItem is Comment s) { var ed = new CommentEditor(s); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.Comment.Update(ed.CurrentComment); db.SaveChanges(); LoadComments(null, null); } } }
		private void DeleteComment(object sender, RoutedEventArgs e) { if (dgComments.SelectedItem is Comment s && ConfirmDelete()) { using var db = new BarsonarContext(); db.Comment.Remove(s); db.SaveChanges(); LoadComments(null, null); } }

		// ================= NEWS =================
		private void LoadNews(object sender, RoutedEventArgs e) { using var db = new BarsonarContext(); dgNews.ItemsSource = db.News.ToList(); }
		private void AddNews(object sender, RoutedEventArgs e) { var ed = new NewsEditor(null); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.News.Add(ed.CurrentNews); db.SaveChanges(); LoadNews(null, null); } }
		private void EditNews(object sender, RoutedEventArgs e) { if (dgNews.SelectedItem is News s) { var ed = new NewsEditor(s); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.News.Update(ed.CurrentNews); db.SaveChanges(); LoadNews(null, null); } } }
		private void DeleteNews(object sender, RoutedEventArgs e) { if (dgNews.SelectedItem is News s && ConfirmDelete()) { using var db = new BarsonarContext(); db.News.Remove(s); db.SaveChanges(); LoadNews(null, null); } }

		// ================= PHOTOS =================
		private void LoadPhotos(object sender, RoutedEventArgs e) { using var db = new BarsonarContext(); dgPhotos.ItemsSource = db.Photo.ToList(); }
		private void AddPhoto(object sender, RoutedEventArgs e) { var ed = new PhotoEditor(null); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.Photo.Add(ed.CurrentPhoto); db.SaveChanges(); LoadPhotos(null, null); } }
		private void EditPhoto(object sender, RoutedEventArgs e) { if (dgPhotos.SelectedItem is Photo s) { var ed = new PhotoEditor(s); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.Photo.Update(ed.CurrentPhoto); db.SaveChanges(); LoadPhotos(null, null); } } }
		private void DeletePhoto(object sender, RoutedEventArgs e) { if (dgPhotos.SelectedItem is Photo s && ConfirmDelete()) { using var db = new BarsonarContext(); db.Photo.Remove(s); db.SaveChanges(); LoadPhotos(null, null); } }

		// ================= PLACES =================
		private void LoadPlaces(object sender, RoutedEventArgs e) { using var db = new BarsonarContext(); dgMain.ItemsSource = db.Place.ToList(); }
		private void AddPlace(object sender, RoutedEventArgs e) { var ed = new PlaceEditor(null); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.Place.Add(ed.CurrentPlace); db.SaveChanges(); LoadPlaces(null, null); } }
		private void EditPlace(object sender, RoutedEventArgs e) { if (dgMain.SelectedItem is Place s) { var ed = new PlaceEditor(s); if (ed.ShowDialog() == true) { using var db = new BarsonarContext(); db.Place.Update(ed.CurrentPlace); db.SaveChanges(); LoadPlaces(null, null); } } }
		private void DeletePlace(object sender, RoutedEventArgs e) { if (dgMain.SelectedItem is Place s && ConfirmDelete()) { using var db = new BarsonarContext(); db.Place.Remove(s); db.SaveChanges(); LoadPlaces(null, null); } }
	}
}