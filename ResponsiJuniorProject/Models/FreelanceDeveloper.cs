namespace ResponsiJuniorProject.Models;

public sealed class FreelanceDeveloper : Developer
{
    public override string StatusKontrak => Freelance;

    public override decimal HitungSkor()
    {
        if (FiturSelesai == 0)
            return 0;

        decimal pembagi = 3m * FiturSelesai;
        return 100m * (pembagi - 2m * JumlahBug) / pembagi;
    }

    public override long HitungGaji()
    {
        long tarifPerFitur = HitungSkor() switch
        {
            >= 80m => 500_000,
            >= 50m => 400_000,
            _ => 250_000
        };

        return tarifPerFitur * FiturSelesai;
    }
}
