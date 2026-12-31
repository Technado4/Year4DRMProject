using System.Collections;
using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public float money;

    private float moneyDisplay = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(updateMoney());
    }

    // Update is called once per frame
    void Update()
    {
        moneyText.text = "€" + moneyDisplay;
        if (moneyDisplay != money)
        {
            StartCoroutine(updateMoney());
        }
    }

    IEnumerator updateMoney()
    {
        yield return new WaitForSecondsRealtime(0.05f);
        if (moneyDisplay < money)
        {
            moneyDisplay ++;
            if (moneyDisplay > money)
            {
                moneyDisplay = money;
            }
            StartCoroutine(updateMoney());
        }
        else if (moneyDisplay > money)
        {
            moneyDisplay --;
            if (moneyDisplay < money)
            {
                moneyDisplay = money;
            }
            StartCoroutine(updateMoney());
        }
    }
}
