namespace BookVerse.GCommon
{
    public class ValidationConstants
    {
        public static class Book
        {
            public const int TitleMinLength = 3;
            public const int TitleMaxLength = 80;
            public const int DescriptionMinLength = 10;
            public const int DescriptionMaxLength = 250;
        }

        public static class Genre
        {
            public const int NameMinLength = 3;
            public const int NameMaxLength = 20;
        }
    }
}
