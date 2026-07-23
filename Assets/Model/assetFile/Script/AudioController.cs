using UnityEngine;

public class AudioController : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;

    public void ToggleAudio()
    {
        if (audioSource != null)
        {
            // Jika suara sedang berputar, maka di-pause (jeda)
            if (audioSource.isPlaying)
            {
                audioSource.Pause();
                // Catatan: Kamu bisa ganti Pause() menjadi Stop() jika ingin suara mengulang dari awal saat dinyalakan lagi.
            }
            // Jika suara sedang tidak berputar, maka di-play (putar)
            else
            {
                audioSource.Play();
            }
        }
        else
        {
            Debug.LogWarning("Audio Source belum dimasukkan ke dalam Inspector!");
        }
    }
}