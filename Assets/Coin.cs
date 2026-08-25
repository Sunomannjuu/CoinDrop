using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Coin : MonoBehaviour
{
    [Tooltip("生成するコインのPrefabをここに設定します。")]
    public GameObject coinPrefab;

    void Start()
    {
        Debug.Log("\n--- [初期化] ゲーム開始！大量コインスポーンを開始します。(所持コイン消費なし) ---");
        // 初期スポーン時は、所持コインチェックを無視して生成する
        for (int i = 0; i < 250; i++)
        {
            SpawnCoinInternal();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("=========================================");
            Debug.Log("ユーザー入力: スペースキーが押されました。所持コインの消費を試みます。");
            SpawnCoinBySpending();
        }
    }

    
    private void SpawnAndInitialize(Vector3 randompos)
    {
        // 1. コインを生成する
        GameObject spawnedCoin = Instantiate(coinPrefab, randompos, Quaternion.identity);

        // 2. 生成されたコインからRigidbodyコンポーネントを取得する
        Rigidbody rb = spawnedCoin.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(Vector3.down * 5f, ForceMode.VelocityChange);
        }
    }

    void SpawnCoinInternal()
    {
        // 初期スポーン位置を計算
        Vector3 randompos = new Vector3(Random.Range(-2f, 2f), 3f, Random.Range(-2f, 2f));

        // 新しい共通化関数を使って生成と初期化を行う
        SpawnAndInitialize(randompos);
    }

    void SpawnCoinBySpending()
    {
        // 所持コインの消費を試みる
        bool success = GameManager.Instance.DecreaseOwnedCoins(1);
        if (success)
        {
            // 生成位置を計算
            Vector3 randompos = new Vector3(Random.Range(-2f, 2f), 3f, Random.Range(-2f, 2f));

            // 新しい共通化関数を使って生成と初期化を行う
            SpawnAndInitialize(randompos);
        }
    }
}
