using UnityEngine;
using TMPro;

public class FinalHintRoom : MonoBehaviour
{
    [Header("Правильная последовательность")]
    public string[] correctSequence = { "Green", "Blue", "Red" };

    [Header("Финал")]
    public GameObject finalDoor;
    public TextMeshProUGUI victoryText;
    public EscapeRoomManager room1Manager; // Ссылка на GameManager (таймер 1-й комнаты)

    [Header("Звуки")]
    public AudioSource audioSource;
    public AudioClip pressSound;
    public AudioClip errorSound;
    public AudioClip doorOpenSound;
    public AudioClip victorySound;

    private int currentIndex = 0;
    private bool solved = false;
    private float startTime;

    void Start()
    {
        startTime = Time.time;
    }

    public void PressColorButton(string colorName)
    {
        if (solved) return;

        // Звук нажатия кнопки
        if (audioSource != null && pressSound != null)
            audioSource.PlayOneShot(pressSound);

        if (colorName == correctSequence[currentIndex])
        {
            currentIndex++;

            if (currentIndex >= correctSequence.Length)
            {
                solved = true;

                // Останавливаем общий таймер из первой комнаты
                if (room1Manager != null)
                    room1Manager.StopTimer();

                // Звук открытия двери
                if (audioSource != null && doorOpenSound != null)
                    audioSource.PlayOneShot(doorOpenSound);

                // Звук победы
                if (audioSource != null && victorySound != null)
                    audioSource.PlayOneShot(victorySound);

                if (finalDoor != null)
                    finalDoor.SetActive(false);

                if (victoryText != null)
                {
                    float total = Time.time - startTime;
                    victoryText.text = $"Победа!\nВремя: {total:F1} сек";
                    victoryText.gameObject.SetActive(true);
                }
            }
        }
        else
        {
            currentIndex = 0;

            // Звук ошибки при неверном порядке
            if (audioSource != null && errorSound != null)
                audioSource.PlayOneShot(errorSound);
        }
    }
}