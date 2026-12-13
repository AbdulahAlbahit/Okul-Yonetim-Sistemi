using Domain.Entity;
using System.ComponentModel.DataAnnotations;

namespace Application.CreationDto
{
    public class CreatedPersonelDto
    {
        [Required(ErrorMessage = "TC olmadan KayitYapilmaz")]
        [Length(minimumLength:11,maximumLength:11)]
        public string TC { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name bos olamaz")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Second Name bos olamaz")]
        public string SecondName { get; set; } = string.Empty;


        [AllowedValues("male", "female", "MALE", "FEMALE", ErrorMessage = "Values can be onley male or female")]
        public string? Gender { get; set; }

        public string? email { get; set; }

        [Range(18, 65)]
        public int? age { get; set; }

        [Range(1, 3, ErrorMessage = "Unvan sadece 1 ile 3 arasinda olabilir  1:Mudur, 2:MudurYardimcisi , 3:Ogretmen")]
        public JobTitle jobTitle { get; set; }

        public string? UzmanAlani { get; set; }

        public int? DersId { get; set; }
    }
}
