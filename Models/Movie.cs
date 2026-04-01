using System.ComponentModel.DataAnnotations;

namespace MIDTERM1WT.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        [Range(1900, 2100)]
        public int ReleaseYear { get; set; }

        [Required]
        public string Genre { get; set; }

       
        [Required]
        [Display(Name = "Image File Name")]
        public string ImgUrl { get; set; }
    }
}