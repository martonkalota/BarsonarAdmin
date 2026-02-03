namespace BarsonarAdmin.Models
{
	public class Photo
	{
		public int id { get; set; }
		public string type { get; set; }
		public int userID { get; set; }
		public int placeID { get; set; }
		public string location { get; set; }
		public bool approved { get; set; }
	}
}