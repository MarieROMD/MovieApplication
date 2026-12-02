using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [Required (ErrorMessage = "le nom du film est obligatoire")]
        [StringLength(100,MinimumLength = 2, ErrorMessage = "le nom du film doit contenir entre 2 et 100 caractères")]
        public string  Name{ get; set; }
        public DateTime DateAdded { get; set; }


        [Range(0, 1000, ErrorMessage = "le stock doit être compris entre 0 et 1000")]
        public int Stock { get; set; }

        public string? PhotoPath { get; set; }

        public Guid?  GenreId { get; set; }

        public Genre? Genre { get; set; }

        public ICollection<Customer> Customers { get; set; } = new List<Customer>();

    }
}