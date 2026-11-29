using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

// MODIFIKASI 2: batas waktu (countdown), kondisi kalah, bonus waktu, dan restart.
// Tutorial asli hanya punya kondisi menang tanpa tekanan waktu dan tanpa cara mengulang.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController player;
    public TextMeshProUGUI timerText;
    public GameObject winTextObject;
    public GameObject loseTextObject;

    [Header("Aturan waktu")]
    public float timeLimit = 45f;
    public float bonusTimePerPickUp = 2f;
    public float lowTimeWarning = 10f;
    public float fallLimitY = -5f;

    public bool IsPlaying { get; private set; } = true;

    private float timeLeft;
    private int totalPickUps;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        timeLeft = timeLimit;
        totalPickUps = GameObject.FindGameObjectsWithTag("PickUp").Length;
        winTextObject.SetActive(false);
        loseTextObject.SetActive(false);
        UpdateTimerText();
    }

    void Update()
    {
        // Tombol R (keyboard) / Start (gamepad) untuk mengulang kapan saja.
        if ((Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame))
        {
            RestartGame();
            return;
        }

        if (!IsPlaying) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame(false);
        }
        else if (player != null && player.transform.position.y < fallLimitY)
        {
            EndGame(false); // jatuh dari arena
        }
        UpdateTimerText();
    }

    public void OnPickUpCollected(int count)
    {
        if (!IsPlaying) return;
        timeLeft += bonusTimePerPickUp;
        if (count >= totalPickUps) EndGame(true);
    }

    void EndGame(bool won)
    {
        IsPlaying = false;
        if (player != null) player.Freeze();
        winTextObject.SetActive(won);
        loseTextObject.SetActive(!won);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateTimerText()
    {
        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft).ToString();
        timerText.color = timeLeft <= lowTimeWarning ? Color.red : Color.white;
    }
}
