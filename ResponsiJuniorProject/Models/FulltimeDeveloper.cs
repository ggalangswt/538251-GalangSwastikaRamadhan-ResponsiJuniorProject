namespace ResponsiJuniorProject.Models;

public sealed class FulltimeDeveloper : Developer
{
    private const long GajiPokok = 5_000_000;
    private const long BayaranPerPoin = 20_000;

    public override string StatusKontrak => Fulltime;

    public override decimal HitungSkor() => 10L * FiturSelesai - 5L * JumlahBug;

    public override long HitungGaji() => GajiPokok + (long)HitungSkor() * BayaranPerPoin;
}
