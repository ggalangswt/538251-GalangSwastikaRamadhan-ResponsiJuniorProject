using System.Globalization;

namespace ResponsiJuniorProject.Models;

public abstract class Developer : BaseEntity
{
    public const string Fulltime = "Fulltime";
    public const string Freelance = "Freelance";

    private string _namaDev = string.Empty;
    private int _fiturSelesai;
    private int _jumlahBug;

    public int IdDev { get; set; }

    public string NamaDev
    {
        get => _namaDev;
        set => _namaDev = value?.Trim() ?? string.Empty;
    }

    public int FiturSelesai
    {
        get => _fiturSelesai;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Fitur selesai tidak boleh negatif.");

            _fiturSelesai = value;
        }
    }

    public int JumlahBug
    {
        get => _jumlahBug;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Jumlah bug tidak boleh negatif.");

            _jumlahBug = value;
        }
    }

    public int? IdProyek { get; set; }
    public string NamaProyek { get; set; } = "—";
    public abstract string StatusKontrak { get; }

    public abstract decimal HitungSkor();
    public abstract long HitungGaji();

    public string GajiText => "Rp " + HitungGaji().ToString("N0", CultureInfo.GetCultureInfo("id-ID"));

    public override bool Validate() =>
        !string.IsNullOrWhiteSpace(NamaDev) &&
        NamaDev.Length <= 100 &&
        FiturSelesai >= 0 &&
        JumlahBug >= 0 &&
        (IdProyek is null or > 0);

    public override string GetInfo() => $"{NamaDev} ({StatusKontrak}) - Gaji: {GajiText}";

    public static Developer Create(string statusKontrak) => statusKontrak switch
    {
        Fulltime => new FulltimeDeveloper(),
        Freelance => new FreelanceDeveloper(),
        _ => throw new ArgumentException("Status kontrak tidak dikenal.", nameof(statusKontrak))
    };
}
