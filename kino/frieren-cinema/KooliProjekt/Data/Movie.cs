namespace KooliProjekt.Data
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public List<string> Subtitles { get; set; }
        public string Format { get; set; }
        public string ImageUrl { get; set; }
        public string AgeRating { get; set; }
        public int RunTimeInSeconds { get; set; }

    }
}