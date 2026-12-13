using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public TextMeshProUGUI scoreText;
    public GameObject gameOverText;
    public GameObject player;

    float timer = 0f;
    bool isGameOver = false;
    float bestScore = 0f;

    void Awake()
    {
        instance = this;
        bestScore = PlayerPrefs.GetFloat("BestScore", 0f);
    }

    void Update()
    {
        // スコア加算
        if (!isGameOver)
        {
            timer += Time.deltaTime;
            scoreText.text = "Score : " + timer.ToString("F1");
        }

        // Rキーでやり直し（いつでも）
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        // ESCキーでタイトルへ戻る（いつでも）
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("TitleScene");
        }
    }

    public void GameOver()
    {
        isGameOver = true;

        if (timer > bestScore)
        {
            bestScore = timer;
            PlayerPrefs.SetFloat("BestScore", bestScore);
            PlayerPrefs.Save();
        }

        gameOverText.GetComponent<TextMeshProUGUI>().text =
            "GAME OVER\n" +
            "Score : " + timer.ToString("F1") + " sec\n" +
            "Best : " + bestScore.ToString("F1") + " sec\n" +
            "R : Retry\n" +
            "ESC : Title";

        gameOverText.SetActive(true);
    }
}