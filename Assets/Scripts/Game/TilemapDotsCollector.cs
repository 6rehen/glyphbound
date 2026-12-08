using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public class TilemapDotsCollector : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;

    private Tilemap dotsTilemap;

    private void Awake()
    {
        dotsTilemap = GetComponent<Tilemap>();
    }

    private void Start()
    {
        if (playerTransform == null)
        {
            GridFall player = FindFirstObjectByType<GridFall>();
            if (player != null)
                playerTransform = player.transform;
        }

        dotsTilemap.CompressBounds();
        int count = 0;

        foreach (Vector3Int pos in dotsTilemap.cellBounds.allPositionsWithin)
        {
            if (dotsTilemap.HasTile(pos))
                count++;
        }

        if (LevelManager.Instance != null)
            LevelManager.Instance.SetTotalDots(count);
    }

    private void Update()
    {
        if (playerTransform == null)
            return;

        Vector3 center = playerTransform.position;

        TryCollectAtWorldPos(center);
        TryCollectAtWorldPos(center + new Vector3(0.25f, 0f, 0f));
        TryCollectAtWorldPos(center + new Vector3(-0.25f, 0f, 0f));
        TryCollectAtWorldPos(center + new Vector3(0f, 0.25f, 0f));
        TryCollectAtWorldPos(center + new Vector3(0f, -0.25f, 0f));
    }

    private void TryCollectAtWorldPos(Vector3 worldPos)
    {
        Vector3Int cellPos = dotsTilemap.WorldToCell(worldPos);
        if (dotsTilemap.HasTile(cellPos))
        {
            dotsTilemap.SetTile(cellPos, null);

            if (LevelManager.Instance != null)
                LevelManager.Instance.CollectDot();
        }
    }
}