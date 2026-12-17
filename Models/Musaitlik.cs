namespace VetKlinik.Models;

// One availability slot of a vet, e.g. Monday 09:00–13:00.
public class Musaitlik
{
    public int Id { get; set; }

    public int VeterinerId { get; set; }        // foreign key (required: int, not int?)
    public Veteriner? Veteriner { get; set; }   // reference navigation

    public DayOfWeek Gun { get; set; }          // stored as integer (0 = Sunday)
    public TimeOnly Baslangic { get; set; }
    public TimeOnly Bitis { get; set; }
}