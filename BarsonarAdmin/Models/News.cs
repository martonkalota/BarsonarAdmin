namespace BarsonarAdmin
{
	public class News
	{
		public int id { get; set; }
		public string text { get; set; }
		public int placeID { get; set; }
		public int userID { get; set; }
		public bool approved { get; set; }
	}
}