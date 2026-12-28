namespace API_de_biblioteca_pessoal.Models
{
    public class Book
    {
        public int? BookId { get; set; }
        public string? NameBook { get; set; }

        public decimal? Value { get; set; }
        public DateTime? DataCadastro { get; set; }

        public int? GenreId { get; set; }
        public Genre? Genre { get; set; }



    }
}
