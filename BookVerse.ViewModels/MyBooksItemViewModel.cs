using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookVerse.ViewModels
{
    public class MyBooksItemViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Title")]
        public string Title { get; set; } = null!;

        public string? CoverImageUrl { get; set; }

        [Display(Name = "Genre")]
        public string Genre { get; set; } = null!;
    }
}
