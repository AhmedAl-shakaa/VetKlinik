using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Validation;

public class DakikaKatiAttribute : ValidationAttribute
{
    private readonly int _kat;

    public DakikaKatiAttribute(int kat) : base("{0} {1} dakikanın katı olmalıdır.")
    {
        _kat = kat;
    }

    public override bool IsValid(object? value)
    {
        if (value is not int dakika)
            return true;                 // empty value is [Required]'s job

        return dakika % _kat == 0;
    }

    public override string FormatErrorMessage(string name)
        => string.Format(ErrorMessageString, name, _kat);
}