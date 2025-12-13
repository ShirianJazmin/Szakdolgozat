using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class proc : MonoBehaviour
{
    public GameObject folyoso;   // 0
    public GameObject egyajtos;  // 1
    public GameObject ketajtos;  // 2
    public GameObject kanyar;    // 3
    public GameObject T;         // 4
    public GameObject elagazas;  // 5
    public GameObject szoba;     // 6
    public GameObject faklya;

    public int[,] map;
    public int[,] rotate;
    public int[,,] walls;

    public int width = 10;
    public int height = 10;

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

                        Instantiate(szoba, pos + offset, rot);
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
    }


    void Cell()
    {
        map = new int[height, width];
        rotate = new int[height, width];
        walls = new int[height, width, 4];

        bool[,] inMaze = new bool[height, width];
        bool[,] inFrontier = new bool[height, width];

        int x = Random.Range(0, width);
        int z = Random.Range(0, height);

        (int px, int pz, int direction)[,] parent = new (int, int, int)[height, width];

        int[] dx = { 0, 1, 0, -1 };
        int[] dz = { -1, 0, 1, 0 };

        System.Random rand = new System.Random();
        List<(int x, int z)> frontier = new List<(int x, int z)>();

        void AddFrontier(int x, int z)
        {
            for (int direction = 0; direction < 4; direction++)
            {
                int nx = x + dx[direction];
                int nz = z + dz[direction];

                if (nx < 0 || nx >= width || nz < 0 || nz >= height)
                {
                    continue;
                }
                   
                if (inMaze[nz, nx] || inFrontier[nz, nx])
                {
                    continue;
                }

                parent[nz, nx] = (x, z, direction);
                inFrontier[nz, nx] = true;
                frontier.Add((nx, nz));
            }
        }

        inMaze[z, x] = true;

        AddFrontier(x, z);

        while (frontier.Count > 0)
        {
            int idx = rand.Next(frontier.Count);
            var (fx, fz) = frontier[idx];
            frontier.RemoveAt(idx);
            inFrontier[fz, fx] = false;

            var (px, pz, direction) = parent[fz, fx];

            walls[pz, px, direction] = 1;

            if (direction == 0)
            {
                walls[fz, fx, 2] = 1;
            }
            else if (direction == 1)
            {
                walls[fz, fx, 3] = 1;
            }
            else if (direction == 2)
            {
                walls[fz, fx, 0] = 1;
            }
            else if (direction == 3)
            {
                walls[fz, fx, 1] = 1;
            }

            inMaze[fz, fx] = true;

            AddFrontier(fx, fz);
        }

        BuildPrefabTypes();
    }
    void BuildPrefabTypes()
    {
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
                }
                else if (east && west)
                {
                    map[i, j] = 1;
                    rotate[i, j] = 0;
                    walls[i, j, 3] = 1;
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
            }
        }
    }
}
