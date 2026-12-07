using System.Collections.Generic;

// BASKLASSEN
public class Film
{
    public string Titel { get; protected set; }
    public string KategoriNamn { get; protected set; }

    public Film(string titel, string kategoriNamn)
    {
        Titel = titel;
        KategoriNamn = kategoriNamn;
    }

    public virtual string HamtaPresentation()
    {
        return $"{Titel} ({KategoriNamn})";
    }
}

// DIN SUBKLASS 1
public class PsykologiskThriller : Film
{
    public PsykologiskThriller(string titel)
        : base(titel, "Psykologiskt drama & thriller") { }

    public override string HamtaPresentation()
    {
        return $"[Mörker & Psykologi] {Titel}";
    }
}

// DIN SUBKLASS 2
public class SocialrealismDrama : Film
{
    public SocialrealismDrama(string titel)
        : base(titel, "Socialrealism & mänskligt drama") { }

    public override string HamtaPresentation()
    {
        return $"[Samhälle & Relationer] {Titel}";
    }
}