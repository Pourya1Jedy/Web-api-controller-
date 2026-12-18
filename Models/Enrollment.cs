
namespace api_controller.Models
{
    public class Course
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Duration { get; set; }

        public string Level { get; set; } = string.Empty;

        public int TeacherId { get; set; }
    }
}
