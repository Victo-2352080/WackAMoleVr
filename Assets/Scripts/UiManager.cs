using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Debut du jeu")]
    [SerializeField] private GameObject debutPanel;

    [Header("Écran principal")]
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Écran de fin")]
    [SerializeField] private GameObject finPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    [SerializeField] private GameManager gameManager;

    public void Start()
    {
        ActiverUIDebut();
    }

    public void UpdateTimer(float time)
    {
        timerText.text = Mathf.CeilToInt(time) + "s";
        scoreText.text = "Score: " + gameManager.Score;
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void UpdateFinalScore(int score)
    {
        finalScoreText.text = "Score final : " + score.ToString();
    }

    public void ActiverUIDebut()
    {
        debutPanel.SetActive(true);
        finPanel.SetActive(false);
        gamePanel.SetActive(false);
    }

    public void ActiverUIJeu()
    {
        debutPanel.SetActive(false);
        finPanel.SetActive(false);
        gamePanel.SetActive(true);
    }

    public void ActiverUIFin()
    {
        debutPanel.SetActive(false);
        gamePanel.SetActive(false);
        finPanel.SetActive(true);
    }
}