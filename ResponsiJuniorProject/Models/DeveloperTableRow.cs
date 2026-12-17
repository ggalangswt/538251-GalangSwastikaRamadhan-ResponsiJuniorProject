namespace ResponsiJuniorProject.Models;

public sealed record DeveloperTableRow(
    int IdDev,
    string NamaDeveloper,
    string StatusKontrak,
    string NamaProyek,
    int JumlahFitur,
    int JumlahBug,
    decimal Skor,
    long TotalGaji)
{
    public static DeveloperTableRow FromDeveloper(Developer developer) => new(
        developer.IdDev,
        developer.NamaDev,
        developer.StatusKontrak,
        developer.NamaProyek,
        developer.FiturSelesai,
        developer.JumlahBug,
        developer.HitungSkor(),
        developer.HitungGaji());
}
