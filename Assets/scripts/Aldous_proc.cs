using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Manual : MonoBehaviour
{
    public GameObject folyoso; // 0
    public GameObject egyajtos; // 1
    public GameObject ketajtos; // 2
    public GameObject kanyar; // 3
    public GameObject T; // 4
    public GameObject elagazas;// 5
    public GameObject szoba;// 6
    public GameObject faklya;
    //public GameObject szoba2;// 7
    public int[,] map;
    public int[,] rotate;
    public int[,,] walls;
    public int width = 10;
    public int height = 10;
    //finishpoint
    public GameObject finishPrefab;

    public GameObject zombiePrefab;
    public int numberOfZombies = 2;
    private List<Vector3> roomPositions = new List<Vector3>();



    void Start()
    {
        Cell();
        PlacePrefabs();

    }

    void PlacePrefabs()
    {
        for (int z = 0; z < map.GetLength(0); z++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                Vector3 pos = new Vector3(30 * x, 0, 30 * z);
                Quaternion rot = Quaternion.Euler(0, rotate[z, x], 0);

                if (map[z, x] == 0)
                {
                    Instantiate(folyoso, pos, rot);
                }
                else if (map[z, x] == 1)
                {
                    Instantiate(egyajtos, pos, rot);

                    if (walls[z, x, 3] == 1)
                    {
                        Vector3 offset = Vector3.zero;

                        if (rotate[z, x] == 90)
                        {
                            offset = new Vector3(0, 0, 12.0f);
                        }
                        else if (rotate[z, x] == 0)
                        {
                            offset = new Vector3(-12.0f, 0, 0);
                        }

                        Vector3 roomPos = pos + offset;
                        Instantiate(szoba, roomPos, rot);
                        roomPositions.Add(roomPos);

                    }
                }
                else if (map[z, x] == 2)
                {
                    Instantiate(ketajtos, pos, rot);
                }
                else if (map[z, x] == 3)
                {
                    Instantiate(kanyar, pos, rot);
                }
                else if (map[z, x] == 4)
                {
                    Instantiate(T, pos, rot);
                }
                else if (map[z, x] == 5)
                {
                    Instantiate(elagazas, pos, rot);
                }

            }
        }

        PlaceFinish();

        SpawnZombies(roomPositions);
    }
    void PlaceFinish()
    {
        List<Vector2Int> zsakutca = new List<Vector2Int>();

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                int open = 0;
                if (walls[z, x, 0] == 1) open++;
                if (walls[z, x, 1] == 1) open++;
                if (walls[z, x, 2] == 1) open++;
                if (walls[z, x, 3] == 1) open++;

                if (open == 1)
                    zsakutca.Add(new Vector2Int(x, z));
            }
        }

        Vector2Int start = new Vector2Int(0, 0);

        Vector2Int farthest = zsakutca[0];
        float max = 0f;

        foreach (var d in zsakutca)
        {
            float dist = Vector2Int.Distance(start, d);
            if (dist > max)
            {
                max = dist;
                farthest = d;
            }
        }


        Vector3 pos = new Vector3(farthest.x * 30,0f, farthest.y * 30);

        Instantiate(finishPrefab, pos, Quaternion.identity);
    }

    void SpawnZombies(List<Vector3> roomPositions)
    {
        int zombiesToSpawn = Mathf.Min(numberOfZombies, roomPositions.Count);

        for (int i = 0; i < roomPositions.Count; i++)
        {
            int rand = Random.Range(i, roomPositions.Count);
            (roomPositions[i], roomPositions[rand]) = (roomPositions[rand], roomPositions[i]);
        }

        for (int i = 0; i < zombiesToSpawn; i++)
        {
            Vector3 spawnPos = roomPositions[i];

            Instantiate(zombiePrefab, spawnPos, Quaternion.identity);
        }
    }



    void Cell()
    {
        map = new int[height, width];
        rotate = new int[height, width];
        walls = new int[height, width, 4];

        bool[,] visited = new bool[height, width];

        int x = Random.Range(0, width);
        int z = Random.Range(0, height);

        visited[z, x] = true;
        int visitedCells = 1;
        int totalCells = width * height;

        int[] dx = { 0, 1, 0, -1 };
        int[] dz = { -1, 0, 1, 0 };

        System.Random random = new System.Random();


        while (visitedCells < totalCells)
        {
            int direction = random.Next(4);// random valasztunk egy iranyt 
            int nx = x + dx[direction]; // uj irany
            int nz = z + dz[direction];

            //meg a terkepen belul vagyunk e
            if (nx >= 0 && nx < width && nz >= 0 && nz < height)
            {
                if (!visited[nz, nx])
                {

                    walls[z, x, direction] = 1;

                    //walls[nz, nx, (direction + 2) % 4] = 1;
                    if (direction == 0)
                    {
                        walls[nz, nx, 2] = 1;
                    }
                    else if (direction == 1)
                    {
                        walls[nz, nx, 3] = 1;
                    }
                    else if (direction == 2)
                    {
                        walls[nz, nx, 0] = 1;
                    }
                    else if (direction == 3)
                    {
                        walls[nz, nx, 1] = 1;
                    }

                    visited[nz, nx] = true;

                    visitedCells++;
                }

                x = nx;
                z = nz;
            }
        }

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                bool north = (walls[i, j, 3] == 1);
                bool south = (walls[i, j, 1] == 1);
                bool east = (walls[i, j, 2] == 1);
                bool west = (walls[i, j, 0] == 1);

                if (north && south && east && west)
                {
                    map[i, j] = 5;
                    rotate[i, j] = 0;
                }
                else if (north && east && west)
                {
                    map[i, j] = 4;
                    rotate[i, j] = 0;
                }
                else if (south && east && west)
                {
                    map[i, j] = 4;
                    rotate[i, j] = 180;
                }
                else if (north && south && east)
                {
                    map[i, j] = 4;
                    rotate[i, j] = 90;
                }
                else if (north && south && west)
                {
                    map[i, j] = 4;
                    rotate[i, j] = 270;
                }
                else if (north && south)
                {
                    map[i, j] = 1;
                    rotate[i, j] = 90;

                    walls[i, j, 3] = 1;
                    //map[i, j] = 6;
                    //rotate[i, j] = 90;

                }
                else if (east && west)
                {
                    map[i, j] = 1;
                    rotate[i, j] = 0;

                    walls[i, j, 3] = 1;
                    //map[i, j] = 6;
                    //rotate[i, j] = 0;
                }
                else if (north && east)
                {
                    map[i, j] = 3;
                    rotate[i, j] = 90;
                }
                else if (north && west)
                {
                    map[i, j] = 3;
                    rotate[i, j] = 0;
                }
                else if (south && east)
                {
                    map[i, j] = 3;
                    rotate[i, j] = 180;
                }
                else if (south && west)
                {
                    map[i, j] = 3;
                    rotate[i, j] = 270;
                }
                else if (north)
                {
                    map[i, j] = 0;
                    rotate[i, j] = 90;
                }
                else if (south)
                {
                    map[i, j] = 0;
                    rotate[i, j] = 270;
                }
                else if (east)
                {
                    map[i, j] = 0;
                    rotate[i, j] = 180;
                }
                else if (west)
                {
                    map[i, j] = 0;
                    rotate[i, j] = 0;
                }

                /*
                else if (north && south)
                {
                    map[i, j] = 1;
                    rotate[i, j] = 90;
                }
                else if (east && west)
                {
                    map[i, j] = 1;
                    rotate[i, j] = 0;
                }
                
                
                else if (north && south)
                {
                    map[i, j] = 2;
                    rotate[i, j] = 90;
                }
                else if (east && west)
                {
                    map[i, j] = 2;
                    rotate[i, j] = 0;
                }
                */

            }
        }
    }
}
