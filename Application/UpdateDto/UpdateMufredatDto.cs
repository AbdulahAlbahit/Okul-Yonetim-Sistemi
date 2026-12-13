using System.ComponentModel.DataAnnotations;

namespace Application.UpdateDto
{
    public class UpdateMufredatDto
    {
        [Range(1, 30)]
        public int HaftalikSaat { get; set; }
    }
}

