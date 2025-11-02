using System.ComponentModel.DataAnnotations;

namespace CRUDOperations.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; }

        [DataType(DataType.Text)]
        public string CreatedBy { get; set; }
    }
}
