using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Town : MonoBehaviour
{
    public TOWN_TYPE eTownType;
    public Network network;
    public List<Segment> RoadSegments;
    TownRenderer roadRenderer;
    List<Intersection> Intersections;
    public GameObject BuildingsGO;
    public GameObject RoadsGO;
    private BuildingGenerator buildings;
    public float fSize;
    int iSeed;

    public bool bInRegion;
    public bool bCapital;

    public enum TOWN_TYPE
    {
        X,
        Y,
        O
    }

    public void Setup(TOWN_TYPE type, float size, int seed)
    {
        eTownType = type;
        fSize = size;
        iSeed = seed;
    }

    void Start()
    {
        buildings = BuildingsGO.GetComponent<BuildingGenerator>();
        roadRenderer = RoadsGO.GetComponent<TownRenderer>();
        Random.InitState(iSeed);
        Generate();
    }

    public void Generate()
    {
        if (Application.isPlaying)
        {
            buildings.Clear();
        }
        

        network = new Network(fSize);
        //Set centre and type of town
        switch (eTownType)
        {
            case TOWN_TYPE.X:
                network.AddCityCentreX(new Vector2(0, 0), 120f); //Alter City Centre to use 3D vectors
                break;
            case TOWN_TYPE.Y:
                network.AddCityCentreY(new Vector2(0, 0), 120f);
                break;
            case TOWN_TYPE.O:
                network.AddCityCentreO(new Vector2(0, 0), 120f);
                break;
            default:
                return; //early out 
        }

        //split segments
        network.SplitSegments(0);
        network.SplitSegments(0);
        network.SplitSegments(1);
        network.SplitSegments(1);
        network.SplitSegments(2);
        network.SplitSegments(3);
        
        roadRenderer.ClearData();

        foreach (Segment segment in network.allSegments)
            roadRenderer.AddRoadSegments(segment);

        foreach (Intersection inter in network.allIntersections)
            roadRenderer.AddIntersection(inter);

        RoadSegments = new List<Segment>(network.allSegments);

        buildings.GenerateBuildings();
    }
}
