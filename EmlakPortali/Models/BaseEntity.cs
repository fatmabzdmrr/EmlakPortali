namespace EmlakPortali.Models
{
    // Hocanın projesindeki BaseEntity yaklaşımı: tüm tablolarda ortak olan alanlar tek yerde tanımlanır.
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime Updated { get; set; } = DateTime.Now;
    }
}
