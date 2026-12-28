using UnityEngine;
using System.Collections.Generic;

public class BreakingPlatform : MonoBehaviour
{
    [Header("Kırılma Efekti")]
    public float sideSpeed = 1.5f;   // Parçalar yanlara ne kadar açılsın
    public float spinSpeed = 180f;   // Dönme hızı
    public float fallGravity = 2f;   // Düşme hızı
    public float pieceLifetime = 1f; // Parçalar kaç saniye sonra silinsin

    private bool isBroken = false;

    // Parça görselleri burada saklanır, her seferinde yeniden oluşturulmaz
    private static Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isBroken || !collision.gameObject.CompareTag("Player")) return;

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

        // Sadece karakter aşağı düşerken kırılsın
        if (playerRb == null || playerRb.linearVelocity.y > 0.1f) return;

        isBroken = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.brokenPlatformJumpSound);
        }

        PlatformDestroyer destroyer = GetComponent<PlatformDestroyer>();
        if (destroyer != null) destroyer.SpawnReplacement();

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            CreatePiece(sr, -1); // Sol yarı
            CreatePiece(sr, 1);  // Sağ yarı
        }

        Destroy(gameObject);
    }

    private void CreatePiece(SpriteRenderer original, int side)
    {
        Sprite source = original.sprite;
        Rect full = source.textureRect;
        float halfWidth = full.width / 2f;
        Rect half = new Rect(side < 0 ? full.x : full.x + halfWidth, full.y, halfWidth, full.height);

        GameObject piece = new GameObject("PlatformParcasi");
        Vector3 offset = new Vector3(side * source.bounds.size.x / 4f, 0f, 0f) + source.bounds.center;
        piece.transform.position = transform.TransformPoint(offset);
        piece.transform.rotation = transform.rotation;
        piece.transform.localScale = transform.lossyScale;

        SpriteRenderer pieceRenderer = piece.AddComponent<SpriteRenderer>();

        string key = source.name + "_" + side;
        if (!cache.TryGetValue(key, out Sprite pieceSprite) || pieceSprite == null)
        {
            pieceSprite = Sprite.Create(source.texture, half, new Vector2(0.5f, 0.5f),
                                        source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            cache[key] = pieceSprite;
        }
        pieceRenderer.sprite = pieceSprite;

        pieceRenderer.color = original.color;
        pieceRenderer.sharedMaterial = original.sharedMaterial;
        pieceRenderer.sortingLayerID = original.sortingLayerID;
        pieceRenderer.sortingOrder = original.sortingOrder;

        Rigidbody2D body = piece.AddComponent<Rigidbody2D>();
        body.gravityScale = fallGravity;
        body.linearVelocity = new Vector2(side * sideSpeed, 1f);
        body.angularVelocity = -side * spinSpeed;

        Destroy(piece, pieceLifetime);
    }
}