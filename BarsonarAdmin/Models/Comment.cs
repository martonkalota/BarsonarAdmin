using System;
namespace BarsonarAdmin.Models
{
	public class Comment
	{
		public int id { get; set; }
		public string commentText { get; set; }
		public int? rating { get; set; }
		public int userID { get; set; }
		public int placeID { get; set; }
		public bool approved { get; set; }
		public DateTime createdAt { get; set; } = DateTime.Now;
		public DateTime updatedAt { get; set; } = DateTime.Now;
	}
}