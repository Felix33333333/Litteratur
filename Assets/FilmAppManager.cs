using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FilmAppManager : MonoBehaviour
{
    [Header("UI-kopplingar")]
    public TextMeshProUGUI kategoriRubrikText;
    public TextMeshProUGUI filmListaText;

    private List<Film> allaFilmer = new List<Film>();
    private string aktivKategori = "";

    void Start()
    {
        FyllFilmDatabas();
        RensaVy();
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

    void RensaVy()
    {
        kategoriRubrikText.text = "";
        filmListaText.text = "";
        aktivKategori = "";
    }

    public void VisaPsykologiskThriller()
    {
        if (aktivKategori == "Thriller")
        {
            RensaVy();
            return;
        }

        aktivKategori = "Thriller";
        kategoriRubrikText.text = "<b>FAVORITFILMER: PSYKOLOGISKT DRAMA & THRILLER</b>\n<size=55%><color=#94A3B8>Mörker, psykologi och spänning  •  5 titlar</color></size>";
        filmListaText.text = "";

        foreach (Film f in allaFilmer)
        {
            if (f is PsykologiskThriller)
            {
                filmListaText.text += "<color=#E50914>▌</color> <b>" + f.HamtaPresentation() + "</b>\n<size=40%> </size>\n";
            }
        }
    }

    public void VisaSocialrealism()
    {
        if (aktivKategori == "Socialrealism")
        {
            RensaVy();
            return;
        }

        aktivKategori = "Socialrealism";
        kategoriRubrikText.text = "<b>FAVORITFILMER: SOCIALREALISM & MÄNSKLIGT DRAMA</b>\n<size=55%><color=#94A3B8>Människan, samhället och relationer  •  3 titlar</color></size>";
        filmListaText.text = "";

        foreach (Film f in allaFilmer)
        {
            if (f is SocialrealismDrama)
            {
                filmListaText.text += "<color=#E50914>▌</color> <b>" + f.HamtaPresentation() + "</b>\n<size=40%> </size>\n";
            }
        }
    }
}