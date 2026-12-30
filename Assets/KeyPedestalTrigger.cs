using UnityEngine;

public class KeyPedestalTrigger : MonoBehaviour
{
    [Header("Настройки")]
    public string expectedObjectName = "Key";
    public GameObject doorToOpen;

    [Header("Звуки")]
    public AudioSource audioSource;
    public AudioClip placeSound;
    public AudioClip doorOpenSound;

    private bool doorOpened = false;

    private void OnTriggerEnter(Collider other)
    {
        if (doorOpened) return;

        if (other.gameObject.name == expectedObjectName)
        {
            doorOpened = true;

            if (audioSource != null && placeSound != null)
                audioSource.PlayOneShot(placeSound);

            if (audioSource != null && doorOpenSound != null)
                audioSource.PlayOneShot(doorOpenSound);

            if (doorToOpen != null)
                doorToOpen.SetActive(false);
        }
    }
}