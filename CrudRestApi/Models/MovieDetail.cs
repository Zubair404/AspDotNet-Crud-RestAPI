namespace CrudRestApi.Models
{
    public class MovieDetail
    {
       public int Id { get; set; }
       public string Description { get; set; }
       public string Director { get; set; }
       public DateTime ReleaseDate { get; set; }
       public int MovieId { get; set; }
    }
}
