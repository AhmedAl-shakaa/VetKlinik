namespace VetKlinik.Data;

// Role names in one place. Using constants instead of "Admin" strings
// means a typo becomes a compile error, not a silent authorization bug.
public static class Roller
{
    public const string Admin = "Admin";
    public const string Veteriner = "Veteriner";
    public const string Uye = "Uye";
}