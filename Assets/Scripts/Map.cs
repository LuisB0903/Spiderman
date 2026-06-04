using UnityEngine;
using System.Collections.Generic;

public class InfiniteBuildings : MonoBehaviour
{
    public GameObject buildingPrefab; // Prefab del edificio (con BoxCollider2D, capa Edificio)
    public Transform player;
    public int gridSize = 3; // Número de edificios por fila/columna (debe ser impar)
    public float buildingSpacing = 10f; // Distancia entre edificios

    private Dictionary<Vector2Int, GameObject> spawnedBuildings = new Dictionary<Vector2Int, GameObject>();

    void Update()
    {
        Vector2 playerPos = player.position;
        Vector2Int playerGrid = new Vector2Int(
            Mathf.RoundToInt(playerPos.x / buildingSpacing),
            Mathf.RoundToInt(playerPos.y / buildingSpacing)
        );

        int halfGrid = gridSize / 2;

        for (int x = -halfGrid; x <= halfGrid; x++)
        {
            for (int y = -halfGrid; y <= halfGrid; y++)
            {
                Vector2Int gridPos = new Vector2Int(playerGrid.x + x, playerGrid.y + y);
                if (!spawnedBuildings.ContainsKey(gridPos))
                {
                    Vector3 spawnPos = new Vector3(gridPos.x * buildingSpacing, gridPos.y * buildingSpacing, 0);
                    GameObject building = Instantiate(buildingPrefab, spawnPos, Quaternion.identity);
                    building.layer = LayerMask.NameToLayer("Edificio");
                    spawnedBuildings.Add(gridPos, building);
                }
            }
        }
    }
}
