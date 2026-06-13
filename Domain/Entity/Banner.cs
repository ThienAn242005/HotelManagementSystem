using Domain.Enums;
using System.ComponentModel.DataAnnotations;
namespace Domain.Entity
{

    public class Banner
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public string? Subtitle { get; set; }

        public string Image { get; set; } = null!;

        public string? Link { get; set; }

        public BannerPosition Position { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}
