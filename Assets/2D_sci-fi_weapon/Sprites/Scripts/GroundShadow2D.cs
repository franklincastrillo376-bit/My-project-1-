using UnityEngine;

public class GroundShadow2D : MonoBehaviour
{
    public Vector2 shadowSize = new Vector2(1.1f, 0.32f);
    public float groundOffsetY = -1.6f;
    public float baseAlpha = 0.45f;

    private GameObject shadowObj;
    private SpriteRenderer shadowSr;
    private PlayerMovement playerMovement;
    private static Sprite cachedShadowSprite;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        EnsureShadowSprite();

        shadowObj = new GameObject("GroundShadow");
        shadowObj.transform.SetParent(transform, false);
        shadowObj.transform.localPosition = new Vector3(0f, groundOffsetY, 0f);
        shadowObj.transform.localScale = new Vector3(shadowSize.x, shadowSize.y, 1f);

        shadowSr = shadowObj.AddComponent<SpriteRenderer>();
        shadowSr.sprite = cachedShadowSprite;
        shadowSr.color = new Color(0f, 0f, 0f, baseAlpha);
        shadowSr.sortingOrder = 0;
    }

    void LateUpdate()
    {
        if (shadowObj == null) return;

        // Keep shadow upright even if parent rotates
        shadowObj.transform.rotation = Quaternion.identity;

        if (playerMovement != null)
        {
            float jump = playerMovement.JumpOffset;
            float shrink = Mathf.Clamp(1f - jump * 0.18f, 0.45f, 1f);
            shadowObj.transform.localScale = new Vector3(shadowSize.x * shrink, shadowSize.y * shrink, 1f);
            shadowObj.transform.localPosition = new Vector3(0f, groundOffsetY, 0f);
            if (shadowSr != null)
            {
                Color c = shadowSr.color;
                c.a = baseAlpha * shrink;
                shadowSr.color = c;
            }
        }
    }

    private static void EnsureShadowSprite()
    {
        if (cachedShadowSprite != null) return;
        Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float dx = (x - 15.5f) / 15.5f;
                float dy = (y - 15.5f) / 15.5f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = d <= 1f ? Mathf.Pow(1f - d, 1.8f) : 0f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        cachedShadowSprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
    }
}
