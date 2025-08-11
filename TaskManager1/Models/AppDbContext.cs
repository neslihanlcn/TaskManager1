using Microsoft.EntityFrameworkCore;

namespace TaskManager1.Models
{
    public class AppDbContext : DbContext
    {
        // Yapıcı metod: dışarıdan gelen ayarları alır
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Veritabanında oluşacak tabloyu temsil eder
        public DbSet<TaskItem> TaskItems { get; set; }

    }
    
}
