using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public AudioSource bgmSource;
    public AudioSource seSource;

    public AudioClip titleBGM;
    public AudioClip gameBGM;

    public AudioClip clickSE;
    public AudioClip damageSE;
    public AudioClip highScoreSE;

    void Awake()
    {
        // シングルトン化（1つだけ残す）
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // BGM用AudioSource自動取得 or 生成
        if (bgmSource == null)
        {
            bgmSource = GetComponent<AudioSource>();
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // SE用AudioSource自動取得 or 生成（別で用意）
        if (seSource == null)
        {
            seSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void PlayTitleBGM()
    {
        if (titleBGM == null) return;

        bgmSource.clip = titleBGM;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlayGameBGM()
    {
        if (gameBGM == null) return;

        bgmSource.clip = gameBGM;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void PlayClick()
    {
        if (clickSE != null)
            seSource.PlayOneShot(clickSE);
    }

    public void PlayDamage()
    {
        if (damageSE != null)
            seSource.PlayOneShot(damageSE);
    }

    public void PlayHighScore()
    {
        if (highScoreSE != null)
            seSource.PlayOneShot(highScoreSE);
    }
}