using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookVerse.ViewModels
{
    public class BookDetailsViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Title")]
        public string Title { get; set; } = null!;

        [Display(Name = "Description")]
        public string Description { get; set; } = null!;

        [Display(Name = "Cover Image URL")]
        public string? CoverImageUrl { get; set; }

        [Display(Name = "Publisher")]
        public string Publisher { get; set; } = null!;

        [Display(Name = "Genre")]
        public string Genre { get; set; } = null!;

        [Display(Name = "Published On")]
        public string PublishedOn { get; set; } = null!;

        public bool IsAuthor { get; set; }
        public bool IsSaved { get; set; }
    }
}
