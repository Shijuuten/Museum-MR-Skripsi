using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceenChange2 : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        // Langsung memuat scene baru tanpa jeda
        SceneManager.LoadScene(sceneName);
    }

    public void Quit()
    {
        Application.Quit();
    }
}