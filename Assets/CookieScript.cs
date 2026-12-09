using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CookieScript : MonoBehaviour
{
    public TextMeshProUGUI cookiesAmountTexts;
    private int cookiesAmount = 0;
    private RectTransform rect;


    void Start()
    {
        rect = GetComponent<RectTransform>();
    }

 
    public void GainCookie()
    {
        cookiesAmount++;
        cookiesAmountTexts.text = cookiesAmount.ToString();
        rect.sizeDelta += new Vector2(1, 1);
    }
}
