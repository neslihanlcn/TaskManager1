using System;
namespace TaskManager1.Models
{
    public class TaskItem
    {
        public int Id { get; set; }                     // Benzersiz ID
        public string Title { get; set; }               // Görev başlığı
        public string Description { get; set; }         // Görev açıklaması
        public DateTime CreatedAt { get; set; } = DateTime.Now; // Oluşturulma zamanı (varsayılan: şimdi)
    }
}
























































