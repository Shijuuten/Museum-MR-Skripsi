using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class sceenchange : MonoBehaviour
{
    [Header("Transition Settings")]
    public Animator transitionAnimator; // Masukkan komponen Animator bawaan Unity ke sini
    public float transitionTime = 3f;   // Waktu tunggu sebelum scene pindah

    public void LoadScene(string sceneName)
    {
        // Memainkan animasi jika Animator sudah di-assign di Inspector
        if (transitionAnimator != null)
        {
            // "Start" adalah nama Trigger yang harus Anda buat di window Animator
            transitionAnimator.SetTrigger("Start");
        }

        StartCoroutine(LoadSceneAsync(sceneName));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        // Menunggu selama 3 detik (atau sesuai transitionTime)
        yield return new WaitForSeconds(transitionTime);

        // Memuat scene baru
        SceneManager.LoadScene(sceneName);
    }

    public void Quit()
    {
        Application.Quit();
    }
}