using UnityEngine;

public class PlatformDestroyer : MonoBehaviour
{
    private PlatformSpawner spawner;
    private bool hasSpawnedNext = false; // Mukerrer uretimi engellemek icin kilit

    void Start()
    {
        // Sahnede duran PlatformSpawner objesine ve onun koduna erisiyoruz
        spawner = FindFirstObjectByType<PlatformSpawner>();
    }

    void Update()
    {
        // Platform ekranýn altýna yaklaþýnca yenisini üret
        if (transform.position.y < Camera.main.transform.position.y - 6f)
        {
            SpawnReplacement();
        }

        // Ekrandan tamamen çýkýnca sil
        if (transform.position.y < Camera.main.transform.position.y - 11f)
        {
            Destroy(gameObject);
        }
    }

    public void SpawnReplacement()
    {
        if (hasSpawnedNext || spawner == null) return; // Her platform sadece 1 kez üretir

        hasSpawnedNext = true;
        spawner.SpawnNewPlatform();
    }
}