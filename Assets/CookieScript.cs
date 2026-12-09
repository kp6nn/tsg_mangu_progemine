using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CookieScript : MonoBehaviour
{
    public TextMeshProUGUI cookiesAmountTexts;
    private RectTransform rect;

    private int cookiesAmount = 0;
    private int increaseCookie = 1;

    void Start()
    {
        rect = GetComponent<RectTransform>();
    }
 
    public void GainCookie()
    {
        cookiesAmount++;
        cookiesAmountTexts.text = cookiesAmount.ToString();
        rect.sizeDelta += new Vector2(increaseCookie, increaseCookie);
    }

    public void IncreaseClickAmount(){
        increaseCookie++;
    }
}
