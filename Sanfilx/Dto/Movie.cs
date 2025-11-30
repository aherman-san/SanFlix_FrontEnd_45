namespace Sanfilx.Dto;

public class Movie : SimpleMovie
{
    public string? Description { get; set; }
    public int LenghtInMinutes { get; set; }
    public int ReleaseYear { get; set; }
    public List<string>? Cast { get; set; }
    public string? PosterUrl { get; set; }
    public string? TrailerUrl { get; set; }

}
