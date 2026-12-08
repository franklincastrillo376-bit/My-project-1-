using System.Collections;
using TMPro;
using UnityEngine;

public class FloatingPopup2D : MonoBehaviour
{
    private static Sprite cachedSparkSprite;

    public static void ShowText(Vector3 worldPos, string message, Color color, float scale = 1f)
    {
        GameObject go = new GameObject("FloatingPopup");
        go.transform.position = worldPos + new Vector3(Random.Range(-0.25f, 0.25f), 0.35f, 0f);

        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = message;
        tmp.fontSize = 4.2f * scale;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.fontStyle = FontStyles.Bold;
        tmp.sortingOrder = 15;

        go.AddComponent<FloatingPopup2D>().StartCoroutine(go.GetComponent<FloatingPopup2D>().AnimateText(tmp));
    }

    public static void SpawnHitSparks(Vector3 worldPos, Color color, int count = 6)
    {
        EnsureSparkSprite();
        GameObject holder = new GameObject("HitSparks");
        holder.transform.position = worldPos;
        holder.AddComponent<FloatingPopup2D>().StartCoroutine(
            holder.GetComponent<FloatingPopup2D>().AnimateSparks(worldPos, color, count)
        );
    }

    public static void SpawnShellCasing(Vector3 worldPos, Vector2 ejectDir)
    {
        EnsureSparkSprite();
        GameObject shell = new GameObject("ShellCasing");
        shell.transform.position = worldPos;
        shell.transform.localScale = new Vector3(0.14f, 0.07f, 1f);

        SpriteRenderer sr = shell.AddComponent<SpriteRenderer>();
        sr.sprite = cachedSparkSprite;
        sr.color = new Color(0.95f, 0.78f, 0.3f, 0.95f);
        sr.sortingOrder = 4;

        shell.AddComponent<FloatingPopup2D>().StartCoroutine(
            shell.GetComponent<FloatingPopup2D>().AnimateShell(shell, sr, ejectDir)
        );
    }

    private IEnumerator AnimateText(TextMeshPro tmp)
    {
        float t = 0f;
        float duration = 0.65f;
        Vector3 start = transform.position;
        Color baseColor = tmp.color;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float ease = 1f - (1f - p) * (1f - p);
            transform.position = start + new Vector3(0f, ease * 1.15f, 0f);
            tmp.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f - p * p);
            yield return null;
        }
        Destroy(gameObject);
    }

    private IEnumerator AnimateSparks(Vector3 origin, Color color, int count)
    {
        GameObject[] sparks = new GameObject[count];
        SpriteRenderer[] srs = new SpriteRenderer[count];
        Vector2[] vels = new Vector2[count];

        for (int i = 0; i < count; i++)
        {
            float ang = Random.Range(0f, 360f);
            vels[i] = (Quaternion.Euler(0f, 0f, ang) * Vector2.right) * Random.Range(2.2f, 4.8f);

            GameObject sp = new GameObject("Spark");
            sp.transform.position = origin;
            sp.transform.localScale = Vector3.one * Random.Range(0.12f, 0.22f);
            SpriteRenderer sr = sp.AddComponent<SpriteRenderer>();
            sr.sprite = cachedSparkSprite;
            sr.color = color;
            sr.sortingOrder = 8;

            sparks[i] = sp;
            srs[i] = sr;
        }

        float t = 0f;
        float duration = 0.25f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            for (int i = 0; i < count; i++)
            {
                if (sparks[i] == null) continue;
                sparks[i].transform.position += (Vector3)(vels[i] * Time.deltaTime);
                vels[i] *= 0.92f;
                Color c = srs[i].color;
                c.a = 1f - p;
                srs[i].color = c;
            }
            yield return null;
        }

        for (int i = 0; i < count; i++)
        {
            if (sparks[i] != null) Destroy(sparks[i]);
        }
        Destroy(gameObject);
    }

    private IEnumerator AnimateShell(GameObject shell, SpriteRenderer sr, Vector2 ejectDir)
    {
        Vector2 vel = (ejectDir.sqrMagnitude > 0.01f ? ejectDir.normalized : Vector2.left) * Random.Range(1.4f, 2.4f);
        vel.y += Random.Range(2.2f, 3.4f);
        float spin = Random.Range(-540f, 540f);
        float t = 0f;
        float duration = 0.45f;

        while (t < duration && shell != null)
        {
            t += Time.deltaTime;
            vel.y -= 14f * Time.deltaTime;
            shell.transform.position += (Vector3)(vel * Time.deltaTime);
            shell.transform.Rotate(0f, 0f, spin * Time.deltaTime);
            Color c = sr.color;
            c.a = 1f - (t / duration);
            sr.color = c;
            yield return null;
        }

        if (shell != null) Destroy(shell);
    }

    private static void EnsureSparkSprite()
    {
        if (cachedSparkSprite != null) return;
        Texture2D tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                float dx = (x - 3.5f) / 3.5f;
                float dy = (y - 3.5f) / 3.5f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, d <= 1f ? 1f - d * d : 0f));
            }
        }
        tex.Apply();
        cachedSparkSprite = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
    }
}
