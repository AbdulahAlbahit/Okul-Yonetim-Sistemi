using System;

namespace Application.DetailDto
{
    public class BildirimDetailDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int? GonderenPersonelId { get; set; }
        public string GonderenAd { get; set; }
        public string Baslik { get; set; }
        public string Mesaj { get; set; }
        public string Tip { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
