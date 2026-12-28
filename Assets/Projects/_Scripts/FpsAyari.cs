using UnityEngine;

public static class FpsAyari
{
    [RuntimeInitializeOnLoadMethod]
    static void Ayarla()
    {
        Application.targetFrameRate = 60;
    }
}