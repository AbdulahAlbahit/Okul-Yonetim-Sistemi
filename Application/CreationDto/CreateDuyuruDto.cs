using Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreateDuyuruDto
    {
        [Required]
        public string Baslik { get; set; }

        [Required]
        public string Icerik { get; set; }

        public DateTime? GecerlilikTarihi { get; set; }
        public Role? HedefRol { get; set; }
        public List<int>? HedefSinifIds { get; set; }
    }
}
