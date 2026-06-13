using Domain.Enums;

namespace Application.DTOs
{
    public class BannerDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Subtitle { get; set; } = null!;
        public string Image { get; set; } = null!;
        public BannerPosition  Position  { get; set; }
        public bool IsActive { get; set; }
    }

}
