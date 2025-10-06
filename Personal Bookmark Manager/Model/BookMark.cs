using System.ComponentModel.DataAnnotations;

namespace Personal_Bookmark_Manager.Model
{
    public class Bookmark
    {
        
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Url { get; set; }
        [Required]
        public string Category { get; set; }
    }
}
