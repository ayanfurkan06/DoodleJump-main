using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [Header("Platform Prefabları")]
    public GameObject[] platformPrefabs;

    [Header("Ayarlar")]
    public int platformCount = 35;
    public float spawnWidth = 4f;
    public float minY = 0.8f;
    public float maxY = 1.5f;

    [Header("Yerleşim Yüksekliği (Offset) Ayarları")]
    [Tooltip("Objelerin platformun ne kadar üzerinde doğacağını ayarlar. Küçülttüğün objeler için bu değerleri düşür.")]
    public float springOffsetY = 0.5f; // Eskiden 0.9f idi
    public float enemyOffsetY = 0.6f;  // Eskiden 1.5f idi
    public float itemOffsetY = 0.7f;   // Kalkan ve Yakıt için (Eskiden 1.2f idi)

    [Header("Yay Üretim Ayarları")]
    public GameObject springPrefab;

    [Header("Düşman Üretim Ayarları")]
    public GameObject enemyPrefab;

    [Header("Yakıt Üretim Ayarları")]
    public GameObject fuelPrefab;
    [Range(0f, 1f)] public float fuelSpawnChance = 0.15f;

    [Header("Kalkan Üretim Ayarları")]
    public GameObject shield1Prefab; 
    public GameObject shield2Prefab; 
    public GameObject shield3Prefab; 
    [Range(0, 100)] public int shieldSpawnChance = 15; 

    private Vector3 spawnPosition = new Vector3();
    private bool lastWasBreaking = false;
    private float lastSpringY = -1000f;

    void Start()
    {
        spawnPosition.y = -2f;

        for (int i = 0; i < platformCount; i++)
        {
            spawnPosition.y += GetGap();
            spawnPosition.x = Random.Range(-spawnWidth, spawnWidth);

            GameObject chosenPrefab = (i == 0) ? platformPrefabs[0] : GetRandomPlatform();
            GameObject newPlatform = Instantiate(chosenPrefab, spawnPosition, Quaternion.identity);

            newPlatform.AddComponent<PlatformDestroyer>();
            SetMovingSpeed(newPlatform);
        }
    }

    public void SpawnNewPlatform()
    {
        spawnPosition.y += GetGap();
        spawnPosition.x = Random.Range(-spawnWidth, spawnWidth);

        GameObject chosenPrefab = GetRandomPlatform();
        GameObject newPlatform = Instantiate(chosenPrefab, spawnPosition, Quaternion.identity);

        newPlatform.AddComponent<PlatformDestroyer>();
        SetMovingSpeed(newPlatform);

        // Kırılan platformun üstüne hiçbir şey koyma
        if (chosenPrefab == platformPrefabs[2]) return;

        int tier = GetTier();
        float[] springChance = { 2.2f, 3f, 4.3f, 5.8f, 7.2f };
        float[] enemyChance = { 1.7f, 2.8f, 4.9f, 7.8f, 11.5f };
        float[] fuelChance = { 0.9f, 1.15f, 1.45f, 1.7f, 1.8f };

        // --- YAY ÜRETİMİ ---
        if (chosenPrefab == platformPrefabs[0] && Random.value * 100f < springChance[tier])
        {
            Vector3 springPos = new Vector3(newPlatform.transform.position.x, newPlatform.transform.position.y + springOffsetY, 0);
            GameObject spawnedSpring = Instantiate(springPrefab, springPos, Quaternion.identity);
            spawnedSpring.transform.SetParent(newPlatform.transform);
            lastSpringY = spawnPosition.y;
        }

        TrySpawnShield(newPlatform);

        // --- DÜŞMAN ÜRETİMİ (yayın üstündeki 35 birimde çıkmaz) ---
        if (newPlatform.transform.childCount == 0 && spawnPosition.y > 60f
            && spawnPosition.y - lastSpringY > 35f && Random.value * 100f < enemyChance[tier])
        {
            Vector3 enemyPos = new Vector3(newPlatform.transform.position.x, newPlatform.transform.position.y + enemyOffsetY, 0);
            GameObject spawnedEnemy = Instantiate(enemyPrefab, enemyPos, Quaternion.identity);
            spawnedEnemy.transform.SetParent(newPlatform.transform);
        }

        // --- YAKIT ÜRETİMİ ---
        if (newPlatform.transform.childCount == 0 && fuelPrefab != null && Random.value * 100f < fuelChance[tier])
        {
            Vector3 fuelPosition = new Vector3(newPlatform.transform.position.x, newPlatform.transform.position.y + itemOffsetY, 0);
            GameObject spawnedFuel = Instantiate(fuelPrefab, fuelPosition, Quaternion.identity);
            spawnedFuel.transform.SetParent(newPlatform.transform);
        }
    }

    private void TrySpawnShield(GameObject platform)
    {
        if (platform.transform.childCount > 0) return;
        float[] shieldChance = { 1.3f, 1.6f, 1.9f, 2.1f, 2.2f };
        if (Random.value * 100f >= shieldChance[GetTier()]) return;

        int currentShield = 0;
        if (ShieldManager.Instance != null)
        {
            currentShield = ShieldManager.Instance.currentShieldLevel;
        }

        if (currentShield >= 3) return;

        int nextRequiredLevel = currentShield + 1;
        GameObject shieldToSpawn = null;

        if (nextRequiredLevel == 1 && shield1Prefab != null) shieldToSpawn = shield1Prefab;
        else if (nextRequiredLevel == 2 && shield2Prefab != null) shieldToSpawn = shield2Prefab;
        else if (nextRequiredLevel == 3 && shield3Prefab != null) shieldToSpawn = shield3Prefab;

        if (shieldToSpawn != null)
        {
            // Yeni itemOffsetY değişkenini kullanıyoruz
            Vector3 shieldPos = new Vector3(platform.transform.position.x, platform.transform.position.y + itemOffsetY, 0);
            GameObject spawnedShield = Instantiate(shieldToSpawn, shieldPos, Quaternion.identity);
            spawnedShield.transform.SetParent(platform.transform);
        }
    }

    private int GetTier()
    {
        float y = spawnPosition.y;
        if (y < 100) return 0;
        if (y < 250) return 1;
        if (y < 450) return 2;
        if (y < 700) return 3;
        return 4;
    }

    private float GetGap()
    {
        float[] min = { 0.8f, 1.0f, 1.3f, 1.6f, 1.8f };
        float[] max = { 1.4f, 1.8f, 2.3f, 2.7f, 3.0f };
        int t = GetTier();
        return Random.Range(min[t], max[t]);
    }

    private void SetMovingSpeed(GameObject platform)
    {
        float[] speeds = { 1.5f, 2f, 2.5f, 3f, 3.2f };
        MovingPlatform moving = platform.GetComponent<MovingPlatform>();
        if (moving != null) moving.speed = speeds[GetTier()];
    }

    private GameObject GetRandomPlatform()
    {
        int[] normal = { 85, 72, 60, 50, 42 };
        int[] mover = { 10, 16, 22, 28, 33 };
        int t = GetTier();
        int chance = Random.Range(0, 100);

        // İki kırılan platform art arda gelmesin
        if (chance >= normal[t] + mover[t] && !lastWasBreaking)
        {
            lastWasBreaking = true;
            return platformPrefabs[2];
        }

        lastWasBreaking = false;
        if (chance >= normal[t] && chance < normal[t] + mover[t]) return platformPrefabs[1];
        return platformPrefabs[0];
    }
}