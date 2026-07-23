using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public GameObject video;
    public GameObject Model;
    public GameObject start;
    public GameObject ray;

    [Header("Pengaturan Animasi")]
    public float durasiAnimasi = 0.5f; // Bisa diubah dari Inspector Unity

    // Variabel untuk menyimpan ukuran asli objek
    private Vector3 ukuranAsliVideo;
    private Vector3 ukuranAsliModel;

    void Start()
    {
        // Menyimpan scale/ukuran asli objek saat game dimulai
        if (video != null) ukuranAsliVideo = video.transform.localScale;
        if (Model != null) ukuranAsliModel = Model.transform.localScale;
    }

    public void Trigger()
    {
        if (video.activeInHierarchy == false && Model.activeInHierarchy == true)
        {
            // Matikan model secara instan
            Model.SetActive(false);

            // Aktifkan video dan mulai animasi munculnya
            video.SetActive(true);
            StartCoroutine(AnimasiMuncul(video, ukuranAsliVideo));

            start.SetActive(true);
            ray.SetActive(true);
        }
        else
        {
            // Matikan video secara instan
            video.SetActive(false);

            // Aktifkan model dan mulai animasi munculnya
            Model.SetActive(true);
            StartCoroutine(AnimasiMuncul(Model, ukuranAsliModel));

            start.SetActive(false);
            ray.SetActive(false);
        }
    }

    // Fungsi Coroutine untuk membuat objek membesar secara perlahan
    private IEnumerator AnimasiMuncul(GameObject objek, Vector3 ukuranTarget)
    {
        float waktu = 0;

        // Mulai dari ukuran 0 (tidak terlihat)
        objek.transform.localScale = Vector3.zero;

        // Looping transisi ukuran selama durasi yang ditentukan
        while (waktu < durasiAnimasi)
        {
            objek.transform.localScale = Vector3.Lerp(Vector3.zero, ukuranTarget, waktu / durasiAnimasi);
            waktu += Time.deltaTime;
            yield return null; // Tunggu hingga frame berikutnya
        }

        // Pastikan ukuran akhirnya benar-benar pas sesuai target saat animasi selesai
        objek.transform.localScale = ukuranTarget;
    }
}