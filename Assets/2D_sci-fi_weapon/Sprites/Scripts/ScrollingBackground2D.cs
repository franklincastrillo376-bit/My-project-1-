using UnityEngine;

public class ScrollingBackground2D : MonoBehaviour
{
    public bool mirrorAlternateTiles = true;
    public float autoScrollSpeed = 0f;

    private Transform[] tiles;
    private float tileWidth;
    private Camera mainCam;

    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;

        mainCam = Camera.main;
        tileWidth = sr.bounds.size.x;
        if (tileWidth <= 0.01f) return;

        tiles = new Transform[3];
        tiles[1] = transform;

        tiles[0] = CreateTileCopy("BG_Left", sr, -tileWidth, mirrorAlternateTiles);
        tiles[2] = CreateTileCopy("BG_Right", sr, tileWidth, mirrorAlternateTiles);
    }

    void LateUpdate()
    {
        if (tiles == null || tileWidth <= 0.01f) return;

        if (autoScrollSpeed != 0f && Time.timeScale > 0f)
        {
            float shift = autoScrollSpeed * Time.deltaTime;
            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i] != null)
                {
                    tiles[i].position += new Vector3(shift, 0f, 0f);
                }
            }
        }

        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;

        float camX = mainCam.transform.position.x;

        for (int i = 0; i < tiles.Length; i++)
        {
            Transform tile = tiles[i];
            if (tile == null) continue;

            float delta = camX - tile.position.x;
            if (delta > tileWidth * 1.5f)
            {
                tile.position += new Vector3(tileWidth * 3f, 0f, 0f);
            }
            else if (delta < -tileWidth * 1.5f)
            {
                tile.position -= new Vector3(tileWidth * 3f, 0f, 0f);
            }
        }
    }

    private Transform CreateTileCopy(string tileName, SpriteRenderer source, float offsetX, bool flipX)
    {
        GameObject copy = new GameObject(tileName);
        copy.transform.position = transform.position + new Vector3(offsetX, 0f, 0f);
        copy.transform.rotation = transform.rotation;
        copy.transform.localScale = transform.localScale;

        SpriteRenderer copySr = copy.AddComponent<SpriteRenderer>();
        copySr.sprite = source.sprite;
        copySr.color = source.color;
        copySr.sortingLayerID = source.sortingLayerID;
        copySr.sortingOrder = source.sortingOrder;
        copySr.flipX = flipX ? !source.flipX : source.flipX;

        return copy.transform;
    }
}
