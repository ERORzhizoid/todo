using System.ComponentModel.DataAnnotations;

namespace todo.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }
        public bool IsAdmin { get; set; }


        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}