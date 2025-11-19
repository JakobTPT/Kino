using KooliProjekt.Data;

public class Showtime
{
	public Showtime()
	{

	}
	public int Id { get; set; }
    public Movie Movie { get; set; }
	public Cinema Cinema { get; set; }
	public string Hall {  get; set; }
	public DateTime StartTime { get; set; }

}
