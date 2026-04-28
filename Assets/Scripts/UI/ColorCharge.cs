using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorCharge : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_Text redColText;
    [SerializeField] private Slider redSlider;
    [SerializeField] private TMPro.TMP_Text greenColText;
    [SerializeField] private Slider greenSlider; 
    [SerializeField] private TMPro.TMP_Text yellowColText;
    [SerializeField] private Slider yellowSlider;

    private int redCol;
    private int greenCol;
    private int yellowCol;
    private const int maxRedCol = 50;
    private const int maxGreenCol = 50; 
    private const int maxYellowCol = 50;

    private void Start()
    {
        redSlider.maxValue = maxRedCol;
        redSlider.value = redCol;

        greenSlider.maxValue = maxGreenCol;
        greenSlider.value = greenCol;

        yellowSlider.maxValue = maxYellowCol;
        yellowSlider.value = yellowCol;
    }

    public IEnumerator SetColorValue(string name, int setValue, float delay = 0.01f)
    {
        switch (name)
        {
            case "red":
                if (setValue == redCol || setValue > maxRedCol) yield return null;
                else if (setValue >= redCol)
                {
                    while (setValue > redCol)
                    {
                        redCol++;
                        redColText.text = redCol.ToString();
                        redSlider.value = redCol;

                        yield return new WaitForSeconds(delay);
                        delay -= delay / 10;
                    }
                }
                else if (setValue <= redCol)
                {
                    while (setValue < redCol)
                    {
                        redCol--;
                        redColText.text = redCol.ToString();
                        redSlider.value = redCol;

                        yield return new WaitForSeconds(delay);
                        delay -= delay / 10;
                    }
                }
                break;
            case "green":
                if (setValue == greenCol || setValue > maxGreenCol) yield return null;
                else if (setValue >= greenCol)
                {
                    while (setValue > greenCol)
                    {
                        greenCol++;
                        greenColText.text = greenCol.ToString();
                        greenSlider.value = greenCol;

                        yield return new WaitForSeconds(delay);
                        delay -= delay / 10;
                    }
                }
                else if (setValue <= greenCol)
                {
                    while (setValue < greenCol)
                    {
                        greenCol--;
                        greenColText.text = greenCol.ToString();
                        greenSlider.value = greenCol;

                        yield return new WaitForSeconds(delay);
                        delay -= delay / 10;
                    }
                }
                break;
            case "yellow":
                if (setValue == yellowCol || setValue > maxYellowCol) yield return null;
                else if (setValue >= yellowCol)
                {
                    while (setValue > yellowCol)
                    {
                        yellowCol++;
                        yellowColText.text = yellowCol.ToString();
                        yellowSlider.value = yellowCol;

                        yield return new WaitForSeconds(delay);
                        delay -= delay / 10;
                    }
                }
                else if (setValue <= yellowCol)
                {
                    while (setValue < yellowCol)
                    {
                        yellowCol--;
                        yellowColText.text = yellowCol.ToString();
                        yellowSlider.value = yellowCol;

                        yield return new WaitForSeconds(delay);
                        delay -= delay / 10;
                    }
                }
                break;
        }
    }

    public int GetCurrentRedCol() => redCol;

    public int GetMaxRedCol() => maxRedCol;

    public int GetCurrentGreenCol() => greenCol;

    public int GetMaxGreenCol() => maxGreenCol;

    public int GetCurrentYellowCol() => yellowCol;

    public int GetMaxYellowCol() => maxYellowCol;
}
