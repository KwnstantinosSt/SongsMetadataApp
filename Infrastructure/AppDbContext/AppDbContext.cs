using Microsoft.EntityFrameworkCore;

namespace Infrastructure.AppDbContext
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
			
		}
	}
}