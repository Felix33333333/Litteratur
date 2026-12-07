using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FilmAppManager : MonoBehaviour
{
    [Header("UI-kopplingar")]
    public TextMeshProUGUI kategoriRubrikText;
    public TextMeshProUGUI filmListaText;

    private List<Film> allaFilmer = new List<Film>();

    void Start()
    {
        FyllFilmDatabas();
        VisaPsykologiskThriller(); // Visar din kategori 1 direkt när appen startar
    }

    void FyllFilmDatabas()
    {
        // Din kategori 1
        allaFilmer.Add(new PsykologiskThriller("Taxi Driver"));
        allaFilmer.Add(new PsykologiskThriller("Nightcrawler"));
        allaFilmer.Add(new PsykologiskThriller("Oldboy"));
        allaFilmer.Add(new PsykologiskThriller("We Need to Talk About Kevin"));
        allaFilmer.Add(new PsykologiskThriller("The Hunt"));

        // Din kategori 2
        allaFilmer.Add(new SocialrealismDrama("City of God"));
        allaFilmer.Add(new SocialrealismDrama("The Elephant Man"));
        allaFilmer.Add(new SocialrealismDrama("The Perks of Being a Wallflower"));
    }

    // Metod för din knapp 1
    public void VisaPsykologiskThriller()
    {
        kategoriRubrikText.text = "Psykologiskt drama & thriller\n<size=60%><color=#AAAAAA>Mörker, psykologi och spänning</color></size>";
        filmListaText.text = "";

        foreach (Film f in allaFilmer)
        {
            if (f is PsykologiskThriller)
            {
                filmListaText.text += "• " + f.HamtaPresentation() + "\n";
            }
        }
    }

    // Metod för din knapp 2
    public void VisaSocialrealism()
    {
        kategoriRubrikText.text = "Socialrealism & mänskligt drama\n<size=60%><color=#AAAAAA>Människan, samhället och relationer</color></size>";
        filmListaText.text = "";

        foreach (Film f in allaFilmer)
        {
            if (f is SocialrealismDrama)
            {
                filmListaText.text += "• " + f.HamtaPresentation() + "\n";
            }
        }
    }
}
