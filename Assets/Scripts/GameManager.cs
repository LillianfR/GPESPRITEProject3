using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game")]
    public int score = 0;
    public int lives = 3;
    public int highScore = 0;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip backgroundMusic;
    public AudioClip shootSound;
    public AudioClip damageSound;
    public AudioClip deathSound;
    public AudioClip astronautPickupSound;
    public AudioClip healthPickupSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadHighScore();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayMusic();
    }

    public void PlayMusic()
    {
        if (musicSource == null)
        {
            Debug.LogWarning("MusicSource is missing on GameManager.");
            return;
        }

        if (backgroundMusic == null)
        {
            Debug.LogWarning("Background Music clip is missing on GameManager.");
            return;
        }

        musicSource.clip = backgroundMusic;
        musicSource.loop = true;

        if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void PlayShootSound()
    {
        PlaySFX(shootSound, "Shoot Sound");
    }

    public void PlayDamageSound()
    {
        PlaySFX(damageSound, "Damage Sound");
    }

    public void PlayDeathSound()
    {
        PlaySFX(deathSound, "Death Sound");
    }

    public void PlayAstronautPickupSound()
    {
        PlaySFX(astronautPickupSound, "Astronaut Pickup Sound");
    }

    public void PlayHealthPickupSound()
    {
        PlaySFX(healthPickupSound, "Health Pickup Sound");
    }

    private void PlaySFX(AudioClip clip, string clipName)
    {
        if (sfxSource == null)
        {
            Debug.LogWarning("SFXSource is missing on GameManager.");
            return;
        }

        if (clip == null)
        {
            Debug.LogWarning(clipName + " clip is missing on GameManager.");
            return;
        }

        Debug.Log("Playing SFX: " + clipName);
        sfxSource.PlayOneShot(clip, 1f);
    }

    public void AddScore(int amount)
    {
        score += amount;

        if (score > highScore)
        {
            highScore = score;
            SaveHighScore();
        }
    }

    public void LoseLife()
    {
        lives--;

        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void ResetGame()
    {
        score = 0;
        lives = 3;
    }

    private void GameOver()
    {
        SaveHighScore();
        SceneManager.LoadScene("5_GameOver");
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    public void ClearHighScore()
    {
        PlayerPrefs.DeleteKey("HighScore");
        highScore = 0;
    }
}