namespace VetKlinik.Models;

public class Klinik
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public TimeOnly AcilisSaati { get; set; }    // opening time
    public TimeOnly KapanisSaati { get; set; }   // closing time
}