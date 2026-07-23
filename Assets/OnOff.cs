using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnOff : MonoBehaviour
{
    public GameObject Objek;

    [Header("Patokan Posisi 1")]
    [Tooltip("Masukkan Empty GameObject (Titik Respawn) di sini")]
    public Transform TitikAwal;

    [Header("Pengaturan Animasi")]
    public float durasiAnimasi = 0.5f;

    private Vector3 ukuranAsliObjek;
    private bool isKinematicAwal; // Menyimpan status kinematic asli dari awal

    void Start()
    {
        if (Objek != null)
        {
            ukuranAsliObjek = Objek.transform.localScale;

            // Simpan status kinematic asli saat aplikasi pertama kali mulai
            Rigidbody rb = Objek.GetComponent<Rigidbody>();
            if (rb != null)
            {
                isKinematicAwal = rb.isKinematic;
            }
        }
    }

    public void Trigger()
    {
        // Pengecekan null agar terhindar dari error jika lupa memasukkan referensi di Inspector
        if (Objek == null || TitikAwal == null) return;

        if (Objek.activeInHierarchy == false)
        {
            // 1. PINDAHKAN DULU KE SPAWN POINT SEBELUM DIAKTIFKAN
            // Mencegah objek terlihat 1 frame di posisi terakhir (Posisi 2)
            Objek.transform.position = TitikAwal.position;
            Objek.transform.rotation = TitikAwal.rotation;

            // 2. Aktifkan dan jalankan animasi
            Objek.SetActive(true);
            StartCoroutine(AnimasiMuncul(Objek, ukuranAsliObjek));
        }
        else
        {
            // 1. Matikan objek
            Objek.SetActive(false);

            // 2. BERSIHKAN FISIKA DAN KEMBALIKAN KE SPAWN POINT
            // Langkah pengamanan ekstra agar saat nanti diaktifkan kondisinya bersih
            Rigidbody rb = Objek.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            Objek.transform.position = TitikAwal.position;
            Objek.transform.rotation = TitikAwal.rotation;
        }
    }

    private IEnumerator AnimasiMuncul(GameObject objekTarget, Vector3 ukuranTarget)
    {
        float waktu = 0;
        Rigidbody rb = objekTarget.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // Tahan fisika selama animasi membesar agar tidak jatuh atau terlempar
            rb.isKinematic = true;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Mulai dari ukuran nol
        objekTarget.transform.localScale = Vector3.zero;

        while (waktu < durasiAnimasi)
        {
            objekTarget.transform.localScale = Vector3.Lerp(Vector3.zero, ukuranTarget, waktu / durasiAnimasi);

            // Kunci posisi di Titik Awal selama animasi membesar 
            // Berguna jika controller MR menyenggol collider saat sedang animasi
            objekTarget.transform.position = TitikAwal.position;
            objekTarget.transform.rotation = TitikAwal.rotation;

            waktu += Time.deltaTime;
            yield return null;
        }

        // Pastikan ukuran dan posisi akhir akurat 100% setelah looping selesai
        objekTarget.transform.localScale = ukuranTarget;
        objekTarget.transform.position = TitikAwal.position;
        objekTarget.transform.rotation = TitikAwal.rotation;

        // Kembalikan fisika ke kondisi aslinya agar bisa digrab dan memiliki gravitasi lagi
        if (rb != null)
        {
            rb.isKinematic = isKinematicAwal;
        }
    }
}