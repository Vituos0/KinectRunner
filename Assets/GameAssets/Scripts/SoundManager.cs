using UnityEngine;

public class SoundManager : MonoBehaviour
{

    [Header("Elements")]
    [SerializeField] private AudioSource coinSFX;
    [SerializeField] private AudioSource hitSFX;
    [SerializeField] private AudioSource JumpSound;



    private void Awake()
    {
        RunPlayerController.JumpSoundSFX += PlayJumpSound;
        Obstacle.onHit += PlayHitSound;
        Coin.onCollection += PlayCoinSound;
    }

    private void OnDestroy()
    {   
        RunPlayerController.JumpSoundSFX -= PlayJumpSound;
        Obstacle.onHit -= PlayHitSound;
        Coin.onCollection -= PlayCoinSound;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void PlayHitSound()
    {
        hitSFX.Play();
    }


    private void PlayJumpSound()
    {
        JumpSound.Play();
    }


    private void PlayCoinSound()
    {
        coinSFX.pitch = Random.Range(1.1f, 1.3f);
        coinSFX.Play();
    }

}
