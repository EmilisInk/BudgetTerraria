using UnityEngine;
using UnityEngine.Tilemaps;
using Unity.Mathematics;
using Random = UnityEngine.Random;
using System.Collections.Generic;

public class Generator : MonoBehaviour
{
    [Header("World Settings")]
    public int worldWidth = 500;
    public int worldHeight = 200;
    public int surfaceHeight = 100;

    [Header("Noise Settings")]
    public float terrainScale = 0.02f;
    public int hillSize = 15;
    public float caveScale = 0.08f;
    public float caveThreshold = 0.45f;

    [Header("Tilemap Settings")]
    public Tilemap tilemap;
    public Tilemap backgroudTilemap;
    public TileBase grassTile;
    public List<TileBase> dirtTile;
    public List<TileBase> stoneTile;
    public TileBase stoneCaveTile;
    public TileBase dirtCaveTile;

    public int seed = 0;

    void Start()
    {
        GenerateWorld();
    }

    void GenerateWorld()
    {
        var randomOffset = new float2(seed, seed);


        for (int x = 0; x < worldWidth; x++)
        {
            var heightNoise = noise.snoise(new float2(x * terrainScale, randomOffset.x));

            var height = surfaceHeight + Mathf.RoundToInt(heightNoise * hillSize);

            for(int y = 0; y < height; y++)
            {
                if (y > height - Random.Range(7, 15))
                {
                    backgroudTilemap.SetTile(new Vector3Int(x, y, 0), dirtCaveTile);
                }
                else
                {
                    backgroudTilemap.SetTile(new Vector3Int(x, y, 0), stoneCaveTile);
                }
            }
            var dirtLimit = Random.Range(7, 15);
            for (int y = 0; y < worldHeight; y++)
            {
                if (y > height) continue;

                //carve cave
                var caveNoise = noise.snoise(new float2(x * terrainScale + randomOffset.x, y * terrainScale + randomOffset.y));

                if (caveNoise > caveThreshold) continue;

                if (y == height)
                {
                    tilemap.SetTile(new Vector3Int(x, height, 0), grassTile);
                    continue;
                }

                if (y > height - dirtLimit)
                {
                    var t = dirtTile[Random.Range(0, dirtTile.Count)];
                    tilemap.SetTile(new Vector3Int(x, y, 0), t);
                }
                else
                {
                    var t = stoneTile[Random.Range(0, stoneTile.Count)];
                    tilemap.SetTile(new Vector3Int(x, y, 0), t);
                }
            }

            for (int y = height; y >= 0; y--)
            {
                var pos = new Vector3Int(x, y, 0);
                if (tilemap.HasTile(pos))
                {
                    tilemap.SetTile(pos, grassTile);
                    break;
                }
            }
        }
    }
}
