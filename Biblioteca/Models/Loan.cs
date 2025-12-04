using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class Loan
    {
        [Key]
        public int Id { get; set; }

        // Foreign key to Book
        public int BookId { get; set; }
        public Book Book { get; set; }

        // capture redundant book title
        [Required]
        public string BookTitle { get; set; }

        // Foreign key to User
        public int UserId { get; set; }
        public User User { get; set; }

        // capture redundant user name
        [Required]
        public string UserName { get; set; }

        [Required]
        public DateTime LoanDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        // status: "activo" | "retrasado" | "devuelto"
        [Required]
        public int Status { get; set; }
    }
}
