namespace API_de_biblioteca_pessoal.Models
{
    public class Genre
    {
        public int? GenreId {get;set;}
        public String? NameGenre { get; set; }

        public ICollection<Book>? Books { get; set; }


    }
}
