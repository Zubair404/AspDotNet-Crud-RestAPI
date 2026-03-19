using System.ComponentModel.DataAnnotations;

namespace CrudRestApi.Models
{
    public class MovieDto
    {
        [Required]
        public string Title { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        [MaxLength(500)] 
        public string Director { get; set; }
        public DateTime ReleaseDate { get; set; }
        [Required]
        public int MovieId { get; set; }
    }
}
