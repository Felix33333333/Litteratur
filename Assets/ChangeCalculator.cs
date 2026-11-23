using UnityEngine;
using TMPro;

public class ChangeCalculator : MonoBehaviour
{
    public TMP_InputField priceInput;
    public TMP_InputField paymentInput;
    public TMP_Text resultText;

    public void CalculateChange()
    {
        // 1. Kontrollera att båda fälten har text
        if (string.IsNullOrEmpty(priceInput.text) || string.IsNullOrEmpty(paymentInput.text))
        {
            resultText.text = "Skriv in både pris och betalning!";
            return;
        }

        // 2. Omvandla text till siffror
        int price = int.Parse(priceInput.text);
        int payment = int.Parse(paymentInput.text);

        // 3. Räkna ut total växel
        int change = payment - price;

        if (change < 0)
        {
            resultText.text = "Pengarna räcker inte!";
            return;
        }

        if (change == 0)
        {
            resultText.text = "Ingen växel tillbaka.";
            return;
        }

        // 4. Här bygger vi upp listan med alla lappar och mynt!
        int remainingChange = change;
        string result = "Växel: " + change + " kr\n\nLämna ut följande:\n";

        // Alla svenska valörer i ordning från störst till minst
        int[] denominations = { 500, 200, 100, 50, 20, 10, 5, 2, 1 };

        foreach (int valuer in denominations)
        {
            int count = remainingChange / valuer; // Hur många får plats?

            if (count > 0)
            {
                if (valuer >= 20)
                {
                    result += count + " st " + valuer + "-lapp" + (count > 1 ? "ar" : "") + "\n";
                }
                else
                {
                    result += count + " st " + valuer + "-krona" + (count > 1 ? "or" : "") + "\n";
                }

                remainingChange %= valuer; // Resten som är kvar att dela ut
            }
        }

        // 5. Visa hela specifikationen på skärmen
        resultText.text = result;
    }
}