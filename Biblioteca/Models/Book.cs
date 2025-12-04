using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        // Foreign key to Author
        public int AuthorId { get; set; }
        public Author Author { get; set; }

        public string ISBN { get; set; }

        // Foreign key to Category
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // status: "disponible" | "prestado"
        [Required]
        public int Status { get; set; }

        // Foreign key to Location
        public int LocationId { get; set; }
        public Location Location { get; set; }

        public string Barcode { get; set; }

        public string Synopsis { get; set; }

        public string CoverUrl { get; set; }

        // number of times loaned
        public int LoanCount { get; set; }

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
