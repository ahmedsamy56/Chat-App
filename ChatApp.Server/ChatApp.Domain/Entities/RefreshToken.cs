using System.ComponentModel.DataAnnotations;

namespace ChatApp.Domain.Entities
{
    public class RefreshToken
    {
        [Key]
        public string Token { get; set; }
        public string UserId { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? RevokedBy { get; set; }
        public DateTime? RevokedDate { get; set; }
        
        // Navigation property
        public virtual AppUser User { get; set; }
    }
}
