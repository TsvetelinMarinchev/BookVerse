using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookVerse.ViewModels
{
    public class BookIndexItemViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Title")]
        public string Title { get; set; } = null!;

        public string? CoverImageUrl { get; set; }

        [Display(Name = "Genre")]
        public string Genre { get; set; } = null!;

        [Display(Name = "Saved")]
        public int SavedCount { get; set; }

        public bool IsAuthor { get; set; }
        public bool IsSaved { get; set; }
    }
}
