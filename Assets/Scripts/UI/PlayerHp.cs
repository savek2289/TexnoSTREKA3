using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHp : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_Text hpText;
    [SerializeField] private Slider slider;

    private int hp;
    private const int maxHp = 20;

    private void Start()
    {
        StartCoroutine(SetUIValue(maxHp));

        slider.maxValue = maxHp;
        slider.value = hp;
    }

    public void SetHp(int value) => hp = value;

    public int GetCurrentHp() => hp;

    public int GetMaxHp() => maxHp;

    public IEnumerator SetUIValue(int setValue, float delay = 0.01f)
    {
        if (setValue == hp || setValue > maxHp) yield return null;
        else if (setValue >= hp)
        {
            while (setValue > hp)
            {
                hp++;
                hpText.text = hp.ToString();
                slider.value = hp;

                yield return new WaitForSeconds(delay);
                delay -= delay / 10;
            }
        }
        else if (setValue <= hp)
        {
            while (setValue < hp)
            {
                hp--;
                hpText.text = hp.ToString();
                slider.value = hp;

                yield return new WaitForSeconds(delay);
                delay -= delay / 10;
            }
        }
    }

}
