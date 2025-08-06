namespace BookCatalog.Domain.Entities
{
    public class Book
    {
        public int Id { get; set; } // Added the missing Id property
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int YearPublished { get; set; } = 0;
        public string Genre { get; set; } = string.Empty;
    }
}
