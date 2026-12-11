namespace Cine.Models;

public class MovieInfo
{
    public double? Score { get; set; }
    public string Overview { get; set; } = string.Empty;
    public int? RuntimeMinutes { get; set; }
    public string ImdbUrl { get; set; } = string.Empty;
    public string LetterboxdUrl { get; set; } = string.Empty;

    /// <summary>Runtime formatted for display, for example "1h 58m"; empty when TMDB has no runtime.</summary>
    public string RuntimeLabel
    {
        get
        {
            if (RuntimeMinutes is not > 0)
                return string.Empty;

            var minutes = RuntimeMinutes.Value;
            if (minutes < 60)
                return $"{minutes}m";

            return minutes % 60 == 0 ? $"{minutes / 60}h" : $"{minutes / 60}h {minutes % 60:00}m";
        }
    }
}
