using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class ShooterTrapManager : MonoBehaviour
{
    [Header("Ресурси")]
    [SerializeField] private TileBase shooterTile; 
    [SerializeField] private GameObject projectilePrefab; 

    [Header("Налаштування стрільби")]
    [SerializeField] private float shootInterval = 2f; 
    [SerializeField] private float startDelay = 1f;    

    private Tilemap tilemap;
    private List<Vector3Int> shooterCells = new List<Vector3Int>();

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
    }

    private void Start()
    {
        ScanMapForShooters();
        
        if (shooterCells.Count > 0)
        {
            InvokeRepeating(nameof(ShootAll), startDelay, shootInterval);
        }
    }

    private void ScanMapForShooters()
    {
        shooterCells.Clear();
        BoundsInt bounds = tilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (tilemap.HasTile(pos) && tilemap.GetTile(pos) == shooterTile)
            {
                shooterCells.Add(pos);
            }
        }
    }

    private void ShootAll()
    {
        foreach (var cellPos in shooterCells)
        {
            if (!tilemap.HasTile(cellPos)) continue;

            Vector3 worldPos = tilemap.GetCellCenterWorld(cellPos);
            Matrix4x4 matrix = tilemap.GetTransformMatrix(cellPos);
            Quaternion rotation = tilemap.transform.rotation * matrix.rotation;

            Vector3 spawnPos = worldPos + (rotation * Vector3.up * 0.5f);

            if (projectilePrefab != null)
            {
                Instantiate(projectilePrefab, spawnPos, rotation, transform);
            }
        }
    }
}