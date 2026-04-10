using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SpawnerMole spawner;
    [SerializeField] private UIManager ui;
    [SerializeField] private float gameDuration = 60f;

    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioSource audioSource;
    private int score;
    public int Score => score;

    private float timer;
    private bool playing;

    public void StartGame()
    {
        timer = gameDuration;
        playing = true;
        score = 0;
        spawner.StartSpawning();
        ui.ActiverUIJeu();
    }

    private void Update()
    {
        if (!playing) return;

        timer -= Time.deltaTime;
        ui.UpdateTimer(timer);

        if (timer <= 0f)
            EndGame();
    }

    private void EndGame()
    {
        playing = false;
        spawner.StopSpawning();
        ui.UpdateFinalScore(score);

        if (audioSource != null && gameOverSound != null)
        {
            audioSource.PlayOneShot(gameOverSound);
        }
        ui.ActiverUIFin();
    }

    public void AddScore(int points)
    {
        score += points;
    }
}