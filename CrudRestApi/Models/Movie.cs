namespace CrudRestApi.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public MovieDetail MovieDetail { get; set; }
    }
}
