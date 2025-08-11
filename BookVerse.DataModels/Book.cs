using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BookVerse.GCommon.ValidationConstants.Book;

namespace BookVerse.DataModels
{
   
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MinLength(TitleMinLength)]
        [MaxLength(TitleMaxLength)]
        public string Title { get; set; } = null!;

        [Required]
        [MinLength(DescriptionMinLength)]
        [MaxLength(DescriptionMaxLength)]
        public string Description { get; set; } = null!;

        public string? CoverImageUrl { get; set; }

        [Required]
        public string PublisherId { get; set; } = null!;
        public IdentityUser Publisher { get; set; } = null!;

        [Required]
        public DateTime PublishedOn { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Genre is required.")]
        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;

        public bool IsDeleted { get; set; } = false;

        public ICollection<UserBook> UsersBooks { get; set; } = new HashSet<UserBook>();
    }
}
