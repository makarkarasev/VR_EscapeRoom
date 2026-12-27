using UnityEngine;

public class ColorPedestalRoom : MonoBehaviour
{
    public GameObject doorToRoom3;
    public AudioSource audioSource;
    public AudioClip placeSound;
    public AudioClip doorOpenSound;

    private int matchedCount = 0;
    private bool doorOpened = false;

    public void RegisterMatch()
    {
        if (doorOpened) return;

        matchedCount++;
        if (audioSource != null && placeSound != null)
            audioSource.PlayOneShot(placeSound);

        if (matchedCount >= 3)
        {
            doorOpened = true;
            if (audioSource != null && doorOpenSound != null)
                audioSource.PlayOneShot(doorOpenSound);

            if (doorToRoom3 != null)
                doorToRoom3.SetActive(false);
        }
    }

    public void UnregisterMatch()
    {
        if (doorOpened) return;
        matchedCount = Mathf.Max(0, matchedCount - 1);
    }
}