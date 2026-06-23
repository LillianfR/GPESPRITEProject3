using UnityEngine;

public class VolumeSlider : MonoBehaviour
{
    public void SetMusicVolume(float volume)
    {
        if (GameManager.Instance != null && GameManager.Instance.musicSource != null)
        {
            GameManager.Instance.musicSource.volume = volume;
        }
    }

    public void SetSFXVolume(float volume)
    {
        if (GameManager.Instance != null && GameManager.Instance.sfxSource != null)
        {
            GameManager.Instance.sfxSource.volume = volume;
        }
    }
}