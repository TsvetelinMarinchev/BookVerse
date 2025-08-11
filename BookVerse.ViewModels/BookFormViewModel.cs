using BookVerse.GCommon;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookVerse.ViewModels
{
    public class BookFormViewModel
    {
        public int? Id { get; set; }

        [Display(Name = "Title")]
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(ValidationConstants.Book.TitleMaxLength,
            MinimumLength = ValidationConstants.Book.TitleMinLength,
            ErrorMessage = "Title must be between {2} and {1} characters.")]
        public string Title { get; set; } = null!;

        [Display(Name = "Description")]
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(ValidationConstants.Book.DescriptionMaxLength,
            MinimumLength = ValidationConstants.Book.DescriptionMinLength,
            ErrorMessage = "Description must be between {2} and {1} characters.")]
        public string Description { get; set; } = null!;

        [Display(Name = "Cover Image URL")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        public string? CoverImageUrl { get; set; }

        [Display(Name = "Published On")]
        [Required(ErrorMessage = "Published date is required.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime PublishedOn { get; set; }

        [Display(Name = "Genre")]
        [Required(ErrorMessage = "Please select a genre.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a genre.")]
        public int GenreId { get; set; }

        public IEnumerable<SelectListItem> Genres { get; set; } = new List<SelectListItem>();
    }
}
