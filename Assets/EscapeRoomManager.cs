using System.Collections;
using UnityEngine;
using TMPro;

public class EscapeRoomManager : MonoBehaviour
{
    [Header("Объекты квеста")]
    public GameObject keyObject;
    public GameObject doorObject;

    [Header("Свет над дверью")]
    public Light doorLight;

    [Header("Таймер и экран победы (TextMeshPro)")]
    public TextMeshPro timerText;
    public TextMeshPro winText;

    [Header("Звуки (можно оставить пустыми, если пока нет файлов)")]
    public AudioSource audioSource;
    public AudioClip buttonClickSound;
    public AudioClip errorSound;
    public AudioClip successSound;
    public AudioClip doorOpenSound;

    [Header("Кнопки для визуальной отдачи")]
    public Transform btnGreen;
    public Transform btnBlue;
    public Transform btnRed;

    // Правильный порядок: 6 нажатий
    private readonly string[] correctOrder = { "Green", "Red", "Blue", "Green", "Blue", "Red" };
    private int currentStep = 0;
    private bool keySpawned = false;
    private bool gameWon = false;
    private float elapsedTime = 0f;

    void Start()
    {
        if (keyObject != null)
            keyObject.SetActive(false);

        if (winText != null)
            winText.gameObject.SetActive(false);

        if (doorLight != null)
            doorLight.color = Color.red;
    }

    void Update()
    {
        if (gameWon) return;

        elapsedTime += Time.deltaTime;

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);
            timerText.text = string.Format("Время: {0:00}:{1:00}", minutes, seconds);
        }
    }

    public void PressButton(string colorName)
    {
        // Визуальный отклик (лёгкое вдавливание кнопки)
        Transform btn = GetButtonTransform(colorName);
        if (btn != null)
            StartCoroutine(AnimateButtonPress(btn));

        if (keySpawned) return;

        if (colorName == correctOrder[currentStep])
        {
            PlaySound(buttonClickSound);
            Debug.Log("Верно! Нажата кнопка: " + colorName);
            currentStep++;

            if (currentStep >= correctOrder.Length)
            {
                keySpawned = true;
                PlaySound(successSound);
                Debug.Log("Код принят! Ключ появился.");

                if (keyObject != null)
                    keyObject.SetActive(true);

                if (doorLight != null)
                    doorLight.color = Color.green;
            }
        }
        else
        {
            PlaySound(errorSound);
            Debug.Log("Неверная кнопка! Сброс последовательности.");
            currentStep = 0;
        }
    }

    public void OpenDoor()
    {
        if (!keySpawned)
        {
            PlaySound(errorSound);
            Debug.Log("Дверь заперта! Сначала найди ключ.");
            return;
        }

        if (gameWon) return;
        gameWon = true;

        PlaySound(doorOpenSound);
        Debug.Log("Дверь открыта! Победа!");

        if (doorObject != null)
            doorObject.SetActive(false);

        if (winText != null)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);
            winText.text = string.Format("ПОБЕДА!\nВремя: {0:00}:{1:00}", minutes, seconds);
            winText.gameObject.SetActive(true);
        }
    }

    // Метод для остановки таймера из 3-й комнаты (FinalHintRoom)
    public void StopTimer()
    {
        gameWon = true;
    }

    private Transform GetButtonTransform(string colorName)
    {
        if (colorName == "Green") return btnGreen;
        if (colorName == "Blue") return btnBlue;
        if (colorName == "Red") return btnRed;
        return null;
    }

    private IEnumerator AnimateButtonPress(Transform btn)
    {
        Vector3 startPos = btn.localPosition;
        // Сдвигаем кнопку чуть вниз/вглубь и возвращаем назад
        btn.localPosition = startPos + new Vector3(0, 0, -0.03f);
        yield return new WaitForSeconds(0.12f);
        btn.localPosition = startPos;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}