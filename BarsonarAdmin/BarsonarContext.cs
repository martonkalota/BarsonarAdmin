using BarsonarAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace BarsonarAdmin
{
	public class BarsonarContext : DbContext
	{
		public DbSet<User> User { get; set; }
		public DbSet<Place> Place { get; set; }
		public DbSet<News> News { get; set; }
		public DbSet<Comment> Comment { get; set; }
		public DbSet<Photo> Photo { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder options)
		{
			var connString = "server=localhost;port=3306;database=barsonar;user=root;password=";
			options.UseMySql(connString, ServerVersion.AutoDetect(connString));
		}
	}
}