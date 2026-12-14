using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance {get; set;}

    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TextMeshProUGUI endText;

    private bool isPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    private void Start()
    {
        titlePanel.SetActive(true);
        endPanel.SetActive(false);
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (isPlaying && SelectionManager.Instance.allUnitsList.Count == 0)
            EndGame("Defeat");
    }

    public void Play()
    {
        titlePanel.SetActive(false);
        Time.timeScale = 1f;
        isPlaying = true;
    }

    public void Win()
    {
        if (isPlaying)
            EndGame("Victory!");
    }

    private void EndGame(string message)
    {
        isPlaying = false;
        Time.timeScale = 0f;
        endText.text = message;
        endPanel.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Application.Quit();
    }
}