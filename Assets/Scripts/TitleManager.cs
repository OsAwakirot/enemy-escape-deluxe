using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    void Start()
    {
        SoundManager.instance.PlayTitleBGM();
    }

    public void StartGame()
    {
        SoundManager.instance.PlayClick();
        SceneManager.LoadScene("MainScene");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SoundManager.instance.PlayClick();
            SceneManager.LoadScene("MainScene");
        }
    }
}