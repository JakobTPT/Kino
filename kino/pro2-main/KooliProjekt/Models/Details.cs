
public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string PosterUrl { get; set; }
    public string Genre { get; set; }
    public string Runtime { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Language { get; internal set; }
    public string Format { get; internal set; }
    public string ImageUrl { get; internal set; }
    public string AgeRating { get; internal set; }
    public int RunTimeInSeconds { get; internal set; }
    public List<string> Subtitles { get; internal set; }
}


//Hmmm
