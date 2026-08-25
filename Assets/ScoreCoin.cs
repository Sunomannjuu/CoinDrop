using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ScorableCoin : MonoBehaviour
{
    private bool hasBeenCollected = false;

    void OnTriggerEnter(Collider other)
    {
        // すでに回収済みの場合、処理を中断する
        if (hasBeenCollected)
        {
            return;
        }

        if (other.gameObject.CompareTag("ScoreArea"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.IncreaseOwnedCoins(1); // コイン一つにつき +1 点
            }

            Destroy(gameObject);
        }
    }
}

