using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BoardManager : MonoBehaviour
{
    public class CellData
    {
        public bool Passable;
        public CellObject ContainedObject;
    }

    private CellData[,] m_BoardData;
    private Tilemap m_Tilemap;
    private Grid m_Grid;
    private List<Vector2Int> m_EmptyCellsList;

    public int Width;
    public int Height;
    public Tile[] GroundTiles;
    public Tile[] WallTiles;

    public FoodObject[] FoodPrefabs;
    public WallObject[] WallPrefabs;
    public ExitCellObject ExitCellPrefab;
    public Enemy[] EnemyPrefabs;
    public StrengthPotionObject[] StrengthPotionPrefabs;
    public DefensePotionObject[] DefensePotionPrefabs;

    [Range(0f, 1f)]
    public float PotionSpawnChance = 0.35f;

    public void Clean()
    {
        if (m_BoardData == null)
        {
            return;
        }

        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                var cellData = m_BoardData[x, y];
                if (cellData.ContainedObject != null)
                {
                    Destroy(cellData.ContainedObject.gameObject);
                }

                SetCellTile(new Vector2Int(x, y), null);
            }
        }
    }

    public void Init()
    {
        m_Tilemap = GetComponentInChildren<Tilemap>();
        m_Grid = GetComponentInChildren<Grid>();

        m_EmptyCellsList = new List<Vector2Int>();
        m_BoardData = new CellData[Width, Height];

        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                Tile tile;
                m_BoardData[x, y] = new CellData();

                if (x == 0 || y == 0 || x == Width - 1 || y == Height - 1)
                {
                    tile = WallTiles[Random.Range(0, WallTiles.Length)];
                    m_BoardData[x, y].Passable = false;
                }
                else
                {
                    tile = GroundTiles[Random.Range(0, GroundTiles.Length)];
                    m_BoardData[x, y].Passable = true;

                    m_EmptyCellsList.Add(new Vector2Int(x, y));
                }

                m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);
            }
        }

        m_EmptyCellsList.Remove(new Vector2Int(1, 1));

        Vector2Int endCoord = new Vector2Int(Width - 2, Height - 2);
        AddObject(Instantiate(ExitCellPrefab), endCoord);
        m_EmptyCellsList.Remove(endCoord);

        GenerateWall();
        GenerateFood();
        GeneratePotions();
        GenerateEnemy();
    }

    void AddObject(CellObject obj, Vector2Int coord)
    {
        CellData data = m_BoardData[coord.x, coord.y];
        obj.transform.position = CellToWorld(coord);
        data.ContainedObject = obj;
        obj.Init(coord);
    }

    void GenerateWall()
    {
        int wallCount = Random.Range(6, 10);
        for (int i = 0; i < wallCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0)
            {
                break;
            }

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);

            WallObject prefabToSpawn = WallPrefabs[Random.Range(0, WallPrefabs.Length)];
            WallObject newWall = Instantiate(prefabToSpawn);
            AddObject(newWall, coord);
        }
    }

    void GenerateFood()
    {
        int foodCount = Random.Range(3, 6);
        for (int i = 0; i < foodCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0)
            {
                break;
            }

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);

            FoodObject prefabToSpawn = FoodPrefabs[Random.Range(0, FoodPrefabs.Length)];
            FoodObject newFood = Instantiate(prefabToSpawn);
            AddObject(newFood, coord);
        }
    }

    void GeneratePotions()
    {
        if (StrengthPotionPrefabs != null
            && StrengthPotionPrefabs.Length > 0
            && m_EmptyCellsList.Count > 0
            && Random.value < PotionSpawnChance)
        {
            int idx = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[idx];
            m_EmptyCellsList.RemoveAt(idx);

            var prefab = StrengthPotionPrefabs[Random.Range(0, StrengthPotionPrefabs.Length)];
            AddObject(Instantiate(prefab), coord);
        }

        if (DefensePotionPrefabs != null
            && DefensePotionPrefabs.Length > 0
            && m_EmptyCellsList.Count > 0
            && Random.value < PotionSpawnChance)
        {
            int idx = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[idx];
            m_EmptyCellsList.RemoveAt(idx);

            var prefab = DefensePotionPrefabs[Random.Range(0, DefensePotionPrefabs.Length)];
            AddObject(Instantiate(prefab), coord);
        }
    }

    void GenerateEnemy()
    {
        if (EnemyPrefabs == null || EnemyPrefabs.Length == 0)
        {
            return;
        }

        int enemyCount = Random.Range(1, 3);
        for (int i = 0; i < enemyCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0)
            {
                break;
            }

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);

            Enemy prefabToSpawn = EnemyPrefabs[Random.Range(0, EnemyPrefabs.Length)];
            Enemy newEnemy = Instantiate(prefabToSpawn);
            AddObject(newEnemy, coord);
        }
    }

    public Vector3 CellToWorld(Vector2Int cellIndex)
    {
        return m_Grid.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    public void SetCellTile(Vector2Int cellIndex, Tile tile)
    {
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

    public Tile GetCellTile(Vector2Int cellIndex)
    {
        return m_Tilemap.GetTile<Tile>(new Vector3Int(cellIndex.x, cellIndex.y, 0));
    }

    public CellData GetCellData(Vector2Int cellIndex)
    {
        if (cellIndex.x < 0 || cellIndex.x >= Width || cellIndex.y < 0 || cellIndex.y >= Height)
        {
            return null;
        }

        return m_BoardData[cellIndex.x, cellIndex.y];
    }
}