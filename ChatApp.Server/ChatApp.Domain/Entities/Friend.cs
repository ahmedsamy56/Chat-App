using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Domain.Entities
{
    public class Friend
    {
        public int Id { get; set; }

        [Required]
        public string UserId1 { get; set; } = null!;

        [Required]
        public string UserId2 { get; set; } = null!;

        public DateTime LastMessageDate { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(UserId1))]
        public AppUser User1 { get; set; } = null!;

        [ForeignKey(nameof(UserId2))]
        public AppUser User2 { get; set; } = null!;
    }
}


