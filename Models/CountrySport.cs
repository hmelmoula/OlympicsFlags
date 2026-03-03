namespace OlympicsFlags.Models
{
    public class CountrySport
    {
        public string Country { get; set; } = "";
        public string Game { get; set; } = "";
        public string Sport { get; set; } = "";
        public string Category { get; set; } = "";   // Indoor / Outdoor
        public string FlagCode { get; set; } = "";   // us, ca, gb ...
    }
}