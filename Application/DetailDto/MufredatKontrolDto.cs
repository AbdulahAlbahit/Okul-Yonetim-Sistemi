using System.Collections.Generic;

namespace Application.DetailDto
{
    public class MufredatKontrolDto
    {
        public int SinifId { get; set; }
        public string SinifNo { get; set; } = string.Empty;
        public bool UygunMu { get; set; }
        public List<string> Uyumsuzluklar { get; set; } = new();
    }
}

