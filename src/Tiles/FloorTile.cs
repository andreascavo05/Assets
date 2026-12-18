using UnityEngine;
using UnityEngine.Tilemaps;

public class FloorTile : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Tilemap tilemap;
    public TileBase floorTile;
    void Start()
    {
        tilemap = GetComponent<Tilemap>();
        if (tilemap == null)
            return;
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {
                tilemap.SetTile(new Vector3Int(x, y, 0), floorTile);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
