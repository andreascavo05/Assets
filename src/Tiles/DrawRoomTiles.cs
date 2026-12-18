
using UnityEngine;
using UnityEngine.Tilemaps;

public class DrawRoomTiles : MonoBehaviour
{
    [Header("Tilemap")]
    public Tilemap floorMap;
    public Tilemap wallMap;

    [Header("Tiles")]
    public TileBase floorTile;
    public TileBase wallTile;

    [Header("Dimensioni")]
    public int width = 10;
    public int height = 10;

    void Start()
    {
        GenerateMap();
    }

    void GenerateMap()
    {
        // Pavimento
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                floorMap.SetTile(
                    new Vector3Int(x, y, 0), floorTile);
            }
        }

        // Muri perimetrali
        for (int x = 0; x < width; x++)
        {
            wallMap.SetTile(new Vector3Int(x, 0, 0), wallTile);
            wallMap.SetTile(new Vector3Int(x, height - 1, 0), wallTile);
        }

        for (int y = 0; y < height; y++)
        {
            wallMap.SetTile(new Vector3Int(0, y, 0), wallTile);
            wallMap.SetTile(new Vector3Int(width - 1, y, 0), wallTile);
        }
    }
}
