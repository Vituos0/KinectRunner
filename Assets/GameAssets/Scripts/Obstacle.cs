using System;
using UnityEngine;

public class Obstacle : MonoBehaviour
{   
    public static Action onHit;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {   
            onHit?.Invoke();
            Debug.Log("Player hit an obstacle!");
            Animator animator = other.GetComponent<Animator>();
            RunPlayerController playerController = other.GetComponent<RunPlayerController>();

            if (animator != null)
            {
                animator.SetTrigger("Die");
            }

            if(playerController != null)
                {
                    playerController.enabled = false;
            }

            GameSessionManager.Instance.Invoke("GameOver",.8f);
        }
    }
}
