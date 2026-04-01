namespace MoviesApp.DTO
{
    public class MovieReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int ReleaseYear { get; set; }
        public string Genre { get; set; }
        public string ImgUrl { get; set; }
    }
}