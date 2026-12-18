using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

// Model: "البيانات كيف تبدو؟" (H02 §1.1)
public class Hizmet
{
    public int Id { get; set; }

    [MaxLength(50)]   
    // Model: what the data looks like (H02 §1.1)
    public string Ad { get; set; } = "";     // service name: Muayene, Aşı...
    public int SureDakika { get; set; }      // duration in minutes
    public decimal Ucret { get; set; }       // price

    // Many-to-many navigation: vets who offer this service.
    // Not a column; EF Core creates a join table for it.
    public List<Veteriner> Veterinerler { get; set; } = [];
}