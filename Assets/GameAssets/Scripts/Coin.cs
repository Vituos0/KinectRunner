using System;
using UnityEngine;


public class Coin : MonoBehaviour
{
    
    public static Action onCollection;
    public int coinValue = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            onCollection?.Invoke();
            GameSessionManager.Instance.AddCoins(coinValue);
            Destroy(gameObject);
        }
    }

   
}
