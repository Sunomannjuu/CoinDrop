using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CoinUIShow : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI coinTextDisplay;

    void Start()
    {
        
        if (GameManager.Instance != null)
        {
            UpdateCoinCount(GameManager.Instance.GetOwnedCoins());
        }
    }

    void Update()
    {
        
    }


    public void UpdateCoinCount(int count)
    {
        
        if (coinTextDisplay != null)
        {
            coinTextDisplay.text = "Coin :" + count ;
        }
    }
}

