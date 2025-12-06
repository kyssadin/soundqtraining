using System.Collections;
using System.Security.Cryptography;
using UnityEngine;

public class ExplosionTriggerScript : MonoBehaviour
{
    public AudioSource explosionSound;
    public ScreenShakeScript screenShake;
    public bool shakeActive = false;

    public void TriggerExplosion(float duration = 2f, float magnitude = 25f)
    {
        explosionSound.Play();
        if (shakeActive)
        {
            StartCoroutine(screenShake.Shake(duration, magnitude));
        }
    }
}
