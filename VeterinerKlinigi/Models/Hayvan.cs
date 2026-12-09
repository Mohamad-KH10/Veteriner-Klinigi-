namespace VeterinerKlinigi.Models
{
    public class Hayvan
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Breed { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;        
        public DateTime BirthDate { get; set; }
        public double Weight { get; set; }

    }
}
