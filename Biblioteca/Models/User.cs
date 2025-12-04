using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        // type: "estudiante" | "staff"
        [Required]
        public string Type { get; set; }

        public string Phone { get; set; }

        // status: "activo" | "sancionado"
        [Required]
        public int Status { get; set; }

        public int Sanctions { get; set; }

        public int ActiveLoans { get; set; }

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
