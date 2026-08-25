using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("初期設定")]
    [Tooltip("ゲーム開始時の初期所持コイン数を設定します。")]
    [SerializeField]
    private int initialOwnedCoins = 10;

    private int ownedCoins;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); 
        }

        InitializeGame();
    }

    private void InitializeGame()
    {
        ownedCoins = initialOwnedCoins;
        Debug.Log("システムメッセージ: GameManagerが初期化されました。所持コイン数: " + ownedCoins);

        UpdateCoinUIScreen();
    }

   
    public void IncreaseOwnedCoins(int amount = 1)
    {
        ownedCoins += amount;
        Debug.Log("システムログ: コイン獲得。現在の所持数: " + ownedCoins);

        
        UpdateCoinUIScreen();
    }

   
    public bool DecreaseOwnedCoins(int amount = 1)
    {
        if (ownedCoins >= amount)
        {
            ownedCoins -= amount;
            Debug.Log("コイン使用。現在の所持数: " + ownedCoins);

           
            UpdateCoinUIScreen();
            return true; 
        }
        else
        {
            Debug.Log("所持コインが足りません。生成は失敗します。");
            return false; 
        }
    }

    // 【UIスクリプト専用】現在の所持数を外部に読み取らせる関数
    public int GetOwnedCoins()
    {
        return ownedCoins;
    }
    public void UpdateCoinUIScreen()
    {
        
        Debug.Log("システムログ: UI更新トリガー発動 - 所持コイン数 " + ownedCoins + " を反映します。");

        // 【重要】以下の行がUIに表示するコアとなるロジックを呼び出しています。
        CoinUIShow uiManager = FindObjectOfType<CoinUIShow>();
        if (uiManager != null)
        {
            uiManager.UpdateCoinCount(ownedCoins);
        }
    }
}
