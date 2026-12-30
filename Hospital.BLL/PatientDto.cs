using Hospital.DAL;

namespace Hospital.BLL;

public class PatientDto
{
    public string Snils { get; set; } = null!;
    public string Fio { get; set; } = null!;
    public string? Pol { get; set; }
    public DateOnly? Birthdate { get; set; }
    public int? StreetId { get; set; }
    public string? StreetName { get; set; }
    public string? Workplace { get; set; }
    public long? Polis { get; set; }
    public string? CardNum { get; set; }
    public string? FlatNum { get; set; }
    public string? HouseNum { get; set; }
}