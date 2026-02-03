using BarsonarAdmin.Models;
using System.Windows;

namespace BarsonarAdmin
{
	public partial class CommentEditor : Window
	{
		public Comment CurrentComment { get; set; }

		public CommentEditor(Comment c)
		{
			InitializeComponent();
			CurrentComment = c ?? new Comment();
			DataContext = CurrentComment;
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = true;
		}
	}
}