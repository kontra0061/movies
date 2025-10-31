using System.ComponentModel.DataAnnotations;

namespace MovieApp
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Tags { get; set; }
        public DateTime ReleaseDate { get; set; }
    }

}
