namespace Banka.Core;

public class BankovniUcet
{
    public decimal Zustatek { get; private set; }

    public BankovniUcet(decimal pocatecniZustatek)
    {
        if (pocatecniZustatek < 0)
            throw new ArgumentOutOfRangeException(nameof(pocatecniZustatek));

        Zustatek = pocatecniZustatek;
    }

    public void Vloz(decimal castka)
    {
        if (castka <= 0)
            throw new ArgumentOutOfRangeException(nameof(castka));

        Zustatek += castka;
    }
}
