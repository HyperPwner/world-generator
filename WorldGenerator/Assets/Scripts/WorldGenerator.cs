using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    //Variables
    public Terrain terrain;

    //Seed
    [Header("Seed")]
    public int iSeed;

    [Header("Water Settings")]
    [Range(1, 200)]
    public float fWaterHeight;
    public GameObject goWater;
    public bool bRandomWaterHeight;

    //TERRAIN VARIABLES
    [Header("Noise Settings")]
    [Header("Terrain Settings")]
    //Noise Data
    public float fNoiseScale;    //noise scale
    public int iOctaves;    //number of octaves
    [Range(0, 1)]
    public float fPersistance; //persistance
    public float fLacunarity; //lacunarity
    public Vector2 v2Offset; //offset
    public bool bUseFalloffMap;

    //Terrain Data
    [Header("Terrain Data")]
    public float terrainHeightMultiplier;
    public AnimationCurve terrainHeightCurve;


    //Falloff Range (how much land is visible)
    [Header("Falloff Map Settings")]
    [Range(1, 5)]
    public float falloffRange;

    //RIVER VARIABLES
    [Header("Rivers Settings")]
    public int iNumberOfRivers;
    public GameObject goRiverSource;
    public List<GameObject> Rivers; 

    //FOREST VARIABLES
    [Header("Forests Settings")]
    [Range(300, 600)]
    public int iForestSize; //Size of forest
    public Forest.TREE_TYPE typeOfTree; //type of tree
    public int iNumberOfForests;
    public GameObject goForest;
    public List<GameObject> Forests;
    public bool bRandomForestSize;

    //SETTLEMENT VARIABLES
    [Header("Town/City Settings")]
    public int iNumberOfTowns;
    [Range(50, 100)]
    public float fTownSize; //Size of the town in units. 50 - 100 based on experimentation with the values
    public GameObject goTown;
    public Town.TOWN_TYPE typeOfTown;
    public bool bRandomTownSize; //If true, size will be a random value between 50 and 100
    public bool bRandomType; //If true, type will be randomised
    public List<GameObject> Towns;

    //REGIONS
    [Header("Region Settings")]
    public int iNumOfRegions;
    public GameObject goRegion;
    public List<GameObject> Regions;

    [Header("Randomise Seed?")]
    public bool randomSeed;

    public struct MapData
    {
        public float[,] heightmap;

        public MapData(float[,] heightmap)
        {
            this.heightmap = heightmap;
        }
    }

    void OnValuesUpdated()
    {
        if (!Application.isPlaying)
        {
            DrawTerrain();
        }
    }

    public void GenerateWorld()
    {
        //Seed
        //Generate new seed if no seed is given
        if (iSeed == 0 || randomSeed)
        {
            iSeed = Random.Range(1, 100000000);
        }

        Random.InitState(iSeed);

        if (Rivers == null)
        {
            Rivers = new List<GameObject>();
        }

        if (Forests == null)
        {
            Forests = new List<GameObject>();
        }

        if (Towns == null)
        {
            Towns = new List<GameObject>();
        }
        
        if (Regions == null)
        {
            Regions = new List<GameObject>();
        }

        //Clear previous elements
        if (Rivers.Count > 0)
        {
            foreach (GameObject river in Rivers)
            {
                Destroy(river);
            }
        }

        if (Forests.Count > 0)
        {
            foreach (GameObject forest in Forests)
            {
                Destroy(forest);
            }
        }
        
        if (Towns.Count > 0)
        {
            foreach (GameObject town in Towns)
            {
                Destroy(town);
            }
        }

        if (Regions.Count > 0)
        {
            foreach (GameObject region in Regions)
            {
                Destroy(region);
            }
        }

        Rivers.Clear();
        Forests.Clear();
        Towns.Clear();
        Regions.Clear();

        //Move water
        fWaterHeight = bRandomWaterHeight ? Random.Range(1.0f, 200.0f) : fWaterHeight;
        goWater.transform.position = new Vector3(0, fWaterHeight, 0);

        //Create terrain data
        DrawTerrain();

        //Create rivers/lakes
        if (iNumberOfRivers > 0)
        {
            for (int i = 0; i < iNumberOfRivers; i++)
            {
                GenerateRiver();
            }
        }

        //Create forest(s)
        if (iNumberOfForests > 0)
        {
            for (int i = 0; i < iNumberOfForests; i++)
            {
                GenerateForest();
            }
        }

        //Create settlements
        if (iNumberOfTowns > 0)
        {
            for (int i = 0; i < iNumberOfTowns; i++)
            {
                GenerateTown();
            }
        }

        //Create regions
        if (iNumOfRegions > 0)
        {
            if (iNumOfRegions < iNumberOfTowns && iNumberOfTowns % iNumOfRegions == 0)
            {
                GenerateRegions();
            }
            else if (iNumOfRegions > iNumberOfTowns)
            {
                Debug.LogError("Number of Regions cannot be greater than the number of towns. Regions not generated.");
            }
            else if (iNumberOfTowns % iNumOfRegions != 0)
            {
                Debug.LogError("Number of Regions must split towns equally. Regions not generated.");
            }
        }
    }

    //TERRAIN FUNCTIONS
    public void DrawTerrain()
    {
        MapData mapData = GenerateTerrainData();
        //Map final heightmap to Terrain
        terrain.terrainData.SetHeights(0, 0, mapData.heightmap);
    }

    MapData GenerateTerrainData()
    {
        

        //Perlin Noise Heightmap
        float[,] heightmap = PerlinNoise.GeneratePerlinHeightmap(terrain.terrainData.heightmapWidth, terrain.terrainData.heightmapHeight, iSeed, fNoiseScale, iOctaves, fPersistance, fLacunarity, v2Offset);

        //Falloff
        float[,] falloffmap = FalloffGenerator.GenerateFalloffMap(terrain.terrainData.heightmapWidth, falloffRange);


        //Combine Heightmaps
        for (int y = 0; y < terrain.terrainData.heightmapHeight; y++)
        {
            for (int x = 0; x < terrain.terrainData.heightmapWidth; x++)
            {
                if (bUseFalloffMap)
                {
                    heightmap[x, y] = Mathf.Clamp01(heightmap[x, y] - falloffmap[x, y]);
                }
                heightmap[x, y] = terrainHeightCurve.Evaluate(heightmap[x, y]) * terrainHeightMultiplier;
            }
        }

        //apply texture splatmap
        if (GetComponent<SplatMap>())
        {
            GetComponent<SplatMap>().AssignSplatMap(terrain, fWaterHeight);
        }
        else
        {
            Debug.LogError("Assign SplatMap to WorldGenerator");
        }

        //return map data
        return new MapData(heightmap);
    }



    //RIVERS
    Vector3 SetRiverSource() //find source
    {
        bool finished = false;
        while (!finished)
        {
            //Get random location
            Vector3 source = new Vector3(Random.Range(-2048.0f, 2048.0f), 1000, Random.Range(-2048.0f, 2048.0f));
            //raycast down
            RaycastHit hit;
            if (Physics.Raycast(source, Vector3.down, out hit, 1000f))
            {
                if (hit.transform.tag != "Water")
                {
                    finished = true;
                    return hit.point;
                }
            }
        }
        return Vector3.zero;
    }

    public void GenerateRiver()
    {
        Vector3 sourcePoint = SetRiverSource();
        GameObject river = Instantiate(goRiverSource, sourcePoint, Quaternion.identity);
        Rivers.Add(river);
        river.GetComponent<River>().Setup(iSeed, gameObject);
    }

    //FOREST FUNCTIONS

    //- place "seed" in flat area
    Vector3 PlaceForestSeed()
    {
        bool finished = false;
        Vector3 seedPosition = new Vector3();

        while(!finished)
        {
            //select random position
            seedPosition = new Vector3(Random.Range(-2048.0f, 2048.0f), 1000, Random.Range(-2048.0f, 2048.0f));

            //make sure forest is in suitable location
            RaycastHit hit;

            if (Physics.Raycast(seedPosition, Vector3.down, out hit, 1000f))
            {
                if (hit.transform.tag == "Land")
                {
                    finished = true;
                    return hit.point;
                }
            }
        }
        return Vector3.zero;
    }

    //- place trees
    void GenerateForest()
    {
        Vector3 seedPos = PlaceForestSeed();
        float size = (bRandomForestSize) ? Random.Range(300, 600) : iForestSize;
        GameObject forest = Instantiate(goForest, seedPos, Quaternion.Euler(0, Random.Range(0, 360), 0));
        Forests.Add(forest);
        //Forests.Add(forest);
        if (forest.GetComponent<Forest>())
        {
            forest.GetComponent<Forest>().Setup(iForestSize, typeOfTree, iSeed);
        }
    }

    //SETTLEMENTS
    //- Select origin point, based on forest and water positions (Can't build in forest, must be near water)
    Vector3 SetTownOrigin()
    {
        bool finished = false;
        Vector3 origin = new Vector3(0, 0, 0);

        while (!finished)
        {
            origin = new Vector3(Random.Range(-2048.0f, 2048.0f), 1000, Random.Range(-2048.0f, 2048.0f));

            //raycast down from new origin
            RaycastHit hit;
            if (Physics.Raycast(origin, Vector3.down, out hit, 1000f))
            {
                if (hit.transform.tag == "Land") //if origin is over land
                {
                    finished = true;
                    return hit.point;
                }
            }
        }
        return Vector3.zero;
    }

    void GenerateTown()
    {
        Vector3 origin = SetTownOrigin();
        if (origin.y <= fWaterHeight) //if origin's position puts it under/on water
        {
            //move origin up
            origin = new Vector3(origin.x, origin.y + 10, origin.z);
        }
        float size = (bRandomTownSize) ? Random.Range(50f, 100f) : fTownSize;

        //Place town and set values
        GameObject town = Instantiate(goTown, origin, Quaternion.Euler(0, Random.Range(0, 360), 0));
        Towns.Add(town);
        if(town.GetComponent<Town>())
        {
            if (bRandomType)
            {
                int type = Random.Range(0, 3);
                switch(type)
                {
                    case 0:
                        town.GetComponent<Town>().Setup(Town.TOWN_TYPE.X, size, iSeed);
                        break;
                    case 1:
                        town.GetComponent<Town>().Setup(Town.TOWN_TYPE.Y, size, iSeed);
                        break;
                    case 2:
                        town.GetComponent<Town>().Setup(Town.TOWN_TYPE.O, size, iSeed);
                        break;
                    default:
                        town.GetComponent<Town>().Setup(Town.TOWN_TYPE.X, size, iSeed);
                        break;

                }
            }
            else
            {
                town.GetComponent<Town>().Setup(typeOfTown, size, iSeed);
            }
        }
        //flatten terrain underneath
        //get terrain at spawn point
        Vector3 temp = (town.transform.position - terrain.gameObject.transform.position);
        Vector3 test;
        test.x = temp.x / terrain.terrainData.size.x;
        test.y = temp.y / terrain.terrainData.size.y;
        test.z = temp.z / terrain.terrainData.size.z;

        int posX = (int)(test.x * terrain.terrainData.heightmapWidth);
        int posY = (int)(test.z * terrain.terrainData.heightmapHeight);

        int offset = 15;

        //get heights of terrain under the town
        float[,] heights = terrain.terrainData.GetHeights(posX - offset, posY - offset, 30, 30);

        for (int x = 0; x < 30; x++)
        {
            for (int y = 0; y < 30; y++)
            {
                heights[x, y] = (town.transform.position.y - 1)/600;
            }
        }

        //set new heights
        terrain.terrainData.SetHeights(posX - offset, posY - offset, heights);
    }

    //REGIONS
    void GenerateRegions()
    {
        GameObject region = Instantiate(goRegion, Vector3.zero, Quaternion.identity);
        Regions.Add(region);
        if (region.GetComponent<RegionGenerator>())
        {
            region.GetComponent<RegionGenerator>().Generate(Towns, iNumOfRegions);
        }
    }
}
