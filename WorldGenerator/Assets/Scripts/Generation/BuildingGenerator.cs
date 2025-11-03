using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//based on code available at: https://github.com/cybercritic/City-Generator

//Line Segment struct
public struct LineSegment
{
    public Vector2 v2PointA { get; set; }
    public Vector2 v2PointB { get; set; }

    public LineSegment(Vector2 pointA, Vector2 pointB)
    {
        v2PointA = pointA;
        v2PointB = pointB;
    }
}

public class BuildingGenerator : MonoBehaviour
{
    public GameObject goBuildingStatic;
    public GameObject goRoads;
    public GameObject goTown;
    public GameObject goInstances;

    private Town town; //Storage for parent Town class

    public List<Building> BuildingsList;

    private List<Segment> splitList;
    public static bool bSplitting = false;

    //Generate Buildings
    public void GenerateBuildings()
    {
        town = goTown.GetComponent<Town>();
        BuildingsList = new List<Building>();

        if (bSplitting || town.RoadSegments == null)
            return;
        bSplitting = true;

        splitList = new List<Segment>(town.RoadSegments);
    }

    //clear all buildings
    public void Clear()
    {
        if (bSplitting)
            bSplitting = false;

        this.splitList = new List<Segment>();
        this.BuildingsList = new List<Building>();

        foreach (Transform child in goInstances.transform)
            Destroy(child.gameObject);
    }
    void Update()
    {
        if (bSplitting)
        {
            CheckSegment(splitList[0]);
            splitList.RemoveAt(0);

            if (this.splitList.Count == 0)
            {
                bSplitting = false;
            }
        }
    }

    //Check segment for building placement
    private void CheckSegment(Segment segment)
    {
        Vector2 start = segment.pointA.v2Point;
        Vector2 end = segment.pointB.v2Point;
        Vector2 dir = (end - start).normalized;
        float distance = Vector2.Distance(start, end);

        Vector2 current = start;
        bool side = true;
        for (float f = TownRenderer.sfRoadWidth; f < distance || side; f += 4.5f)
        {
            //switch side of the road
            if (f > distance && side)
            {
                side = false;
                f = TownRenderer.sfRoadWidth;
            }

            Vector2 per = new Vector2(-dir.y, dir.x);
            if (side)
                per *= -1;

            //try to put some building into the spot
            for (int i = 0; i < 10; i++)
            {
                //get road level adjustment
                float level = 2.0f - (segment.iLevel / 3f);//0,0.33,0.66,1

                //get building dimensions
                float width = Random.Range(1.75f, 2f) * level;
                float length = Random.Range(1.75f, 2f) * level;
                float height = Random.Range(2.5f, 10f) * level;

                //get building center
                Vector2 roadOffset = per.normalized * (TownRenderer.sfRoadWidth * 1.25f + length);
                Vector2 tc = start + (dir * f) + roadOffset;

                if (f - width < 0 || f + width > distance)
                    continue;

                Vector3 center = new Vector3(tc.x, 0, tc.y);

                //get building size
                Vector3 size = new Vector3(length, width, height);

                //set building
                GameObject buildingObj = GameObject.Instantiate(goBuildingStatic);
                buildingObj.transform.parent = goInstances.transform;
                buildingObj.transform.name = "building_" + BuildingsList.Count.ToString("D5");

                Building building = new Building(center, size, GetRotation(dir) - (side ? 180 : 0));
                building.AddThisGameObject(buildingObj);
                AddBuildingMesh(building);
                building.AddCollider();

                if (ConfirmValidPlacement(building))
                {
                    BuildingsList.Add(building);
                    break;
                }
                else
                    GameObject.DestroyImmediate(buildingObj);
            }
        }
    }

    //Adds mesh of a building
	private void AddBuildingMesh(Building building)
    {
        building.goThisObject.GetComponent<MeshFilter>().mesh = new Mesh();

        Mesh mesh = building.goThisObject.GetComponent<MeshFilter>().mesh;
        //Quaternion rot = Quaternion.Euler(0, rotation, 0);

        //get mesh details
        List<int> triangles = mesh.vertexCount == 0 ? new List<int>() : new List<int>(mesh.GetTriangles(0));
        List<Vector3> vertices = new List<Vector3>(mesh.vertices);
        List<Vector3> normals = new List<Vector3>(mesh.normals);
        List<Vector2> uvs = new List<Vector2>(mesh.uv);

        //get last triangle
        int last = vertices.Count;

        //front quad
        Vector3 TL = new Vector3(+building.v3Size.x, +building.v3Size.z, -building.v3Size.y);
        Vector3 TR = new Vector3(-building.v3Size.x, +building.v3Size.z, -building.v3Size.y);
        Vector3 BL = new Vector3(+building.v3Size.x, 0f, -building.v3Size.y);
        Vector3 BR = new Vector3(-building.v3Size.x, 0f, -building.v3Size.y);

        int[] tris = null;
        Vector3[] norms = null;
        Vector2[] uv = null;
        this.CreateQuad(new Vector3[] { TL, TR, BL, BR }, ref last, out tris, out norms, out uv);

        triangles.AddRange(tris);
        normals.AddRange(norms);
        vertices.AddRange(new Vector3[] { TL, TR, BL, BR });
        uvs.AddRange(uv);

        //right quad
        TL = new Vector3(+building.v3Size.x, +building.v3Size.z, +building.v3Size.y);
        TR = new Vector3(+building.v3Size.x, +building.v3Size.z, -building.v3Size.y);
        BL = new Vector3(+building.v3Size.x, 0f, +building.v3Size.y);
        BR = new Vector3(+building.v3Size.x, 0f, -building.v3Size.y);

        tris = null;
        norms = null;
        uv = null;
        this.CreateQuad(new Vector3[] { TL, TR, BL, BR }, ref last, out tris, out norms, out uv);

        triangles.AddRange(tris);
        normals.AddRange(norms);
        vertices.AddRange(new Vector3[] { TL, TR, BL, BR });
        uvs.AddRange(uv);

        //left quad
        TL = new Vector3(-building.v3Size.x, +building.v3Size.z, -building.v3Size.y);
        TR = new Vector3(-building.v3Size.x, +building.v3Size.z, +building.v3Size.y);
        BL = new Vector3(-building.v3Size.x, 0f, -building.v3Size.y);
        BR = new Vector3(-building.v3Size.x, 0f, +building.v3Size.y);

        tris = null;
        norms = null;
        uv = null;
        this.CreateQuad(new Vector3[] { TL, TR, BL, BR }, ref last, out tris, out norms, out uv);

        triangles.AddRange(tris);
        normals.AddRange(norms);
        vertices.AddRange(new Vector3[] { TL, TR, BL, BR });
        uvs.AddRange(uv);

        //back quad
        TL = new Vector3(-building.v3Size.x, +building.v3Size.z, +building.v3Size.y);
        TR = new Vector3(+building.v3Size.x, +building.v3Size.z, +building.v3Size.y);
        BL = new Vector3(-building.v3Size.x, 0f, +building.v3Size.y);
        BR = new Vector3(+building.v3Size.x, 0f, +building.v3Size.y);

        tris = null;
        norms = null;
        uv = null;
        this.CreateQuad(new Vector3[] { TL, TR, BL, BR }, ref last, out tris, out norms, out uv);

        triangles.AddRange(tris);
        normals.AddRange(norms);
        vertices.AddRange(new Vector3[] { TL, TR, BL, BR });
        uvs.AddRange(uv);

        //top quad
        TL = new Vector3(+building.v3Size.x, +building.v3Size.z, +building.v3Size.y);
        TR = new Vector3(-building.v3Size.x, +building.v3Size.z, +building.v3Size.y);
        BL = new Vector3(+building.v3Size.x, +building.v3Size.z, -building.v3Size.y);
        BR = new Vector3(-building.v3Size.x, +building.v3Size.z, -building.v3Size.y);

        tris = null;
        norms = null;
        uv = null;
        this.CreateQuad(new Vector3[] { TL, TR, BL, BR }, ref last, out tris, out norms, out uv);

        triangles.AddRange(tris);
        normals.AddRange(norms);
        vertices.AddRange(new Vector3[] { TL, TR, BL, BR });
        uvs.AddRange(uv);

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs.ToArray();
        mesh.RecalculateNormals();
    }

    //return true if building intersects road
	private bool IntersectsRoad(Building building)
    {
        //can be made more efficient, currently evaluates all roads, check distance if needed
        foreach (Segment segment in town.RoadSegments)
        {
            Ray ray = new Ray(segment.ToVector3(true), segment.ToVector3(false) - segment.ToVector3(true));
            RaycastHit hit = new RaycastHit();
            float distance = Vector2.Distance(segment.pointA.v2Point, segment.pointB.v2Point);
            building.thisCollider.Raycast(ray, out hit, distance);

            if (building.thisCollider.Raycast(ray, out hit, distance))
            {
                return true;
            }
        }
        return false;
    }

	private float GetRotation(Vector3 dir)
    {
        float a1 = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
        a1 += a1 < 0 ? 360 : 0;

        return a1;
    }


    //create a building quad given 4 points and last index
	private void CreateQuad(Vector3[] vertices, ref int last, out int[] triangles, out Vector3[] normals, out Vector2[] uvs)
    {
        //create vertices
        Vector3 vertTL = vertices[0];
        Vector3 vertTR = vertices[1];
        Vector3 vertBL = vertices[2];
        Vector3 vertBR = vertices[3];

        //set triangles
        triangles = new int[] { last, last + 2, last + 1, last + 1, last + 2, last + 3 };
        last += 4;

        //get normals... gonna auto calculate
        Vector3 nTL = Vector3.Cross((vertTR - vertTL), (vertBL - vertTL));

        //set normals
        normals = new Vector3[] { };

        //set uvs
        uvs = new Vector2[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(1, 0) };
    }

    //confirm if new building placement is valid
    private bool ConfirmValidPlacement(Building building)
    {
        //check this building with all other withing given distance
        foreach (Building other in this.BuildingsList)
            if (Vector3.Distance(building.v3Center, other.v3Center) > 25f)
                continue;
            else if (building.DoesIntersect(other))
                return false;

        if (this.IntersectsRoad(building))
            return false;

        return true;
    }
}

public class Building
{
    public Vector3 v3Center; //building centre
    public Vector3 v3Size; //building size
    public float fRotation; //building rotation
    public BoxCollider thisCollider;
    public GameObject goThisObject;

    public Building(Vector3 center, Vector3 size, float rotation)
    {
        v3Center = new Vector3(center.x, center.y, center.z);
        v3Size = new Vector3(size.x, size.y, size.z);

        fRotation = rotation > 360 ? rotation - 360 : rotation;
        fRotation = rotation < 0 ? rotation + 360 : rotation;
    }

    public void AddThisGameObject(GameObject gameObject)
    {
        goThisObject = gameObject;

        goThisObject.transform.localPosition = v3Center;
        goThisObject.transform.localRotation = Quaternion.Euler(0, fRotation, 0);
    }

    public void AddCollider()
    {
        thisCollider = goThisObject.GetComponent<BoxCollider>();
        thisCollider.size = new Vector3(v3Size.x * 2 + TownRenderer.sfRoadWidth, v3Size.z + 0.75f, v3Size.y * 2 + TownRenderer.sfRoadWidth);
        thisCollider.center = new Vector3(0, v3Size.z / 2.0f, 0);
    }

    public bool DoesIntersect(Building building)
    {
        Vector3[] MyPoints = GetWorldBase();
        Vector3[] OtherPoints = building.GetWorldBase();

        //new code, does a quicker line intersect check
        for (int me = 0; me < 4; me++)
        {
            LineSegment myLine = new LineSegment(new Vector2(MyPoints[me % 4].x, MyPoints[me % 4].z),
                                                 new Vector2(MyPoints[(me + 1) % 4].x, MyPoints[(me + 1) % 4].z));

            for (int other = 0; other < 4; other++)
            {
                LineSegment otherLine = new LineSegment(new Vector2(OtherPoints[other % 4].x, OtherPoints[other % 4].z),
                                                        new Vector2(OtherPoints[(other + 1) % 4].x, OtherPoints[(other + 1) % 4].z));
                Vector2 I0, I1;
                if (Segmentation.IntersectTwoSegments(myLine, otherLine, out I0, out I1) != 0)
                    return true;
            }
        }

        return false;
    }

    public Vector3[] GetWorldBase()
    {
        Vector3[] result = new Vector3[4];
        Quaternion rot = Quaternion.Euler(0, fRotation, 0);

        result[0] = (rot * new Vector3(-v3Size.x, 0, -v3Size.y)) + v3Center;
        result[1] = (rot * new Vector3(+v3Size.x, 0, -v3Size.y)) + v3Center;
        result[2] = (rot * new Vector3(-v3Size.x, 0, +v3Size.y)) + v3Center;
        result[3] = (rot * new Vector3(+v3Size.x, 0, +v3Size.y)) + v3Center;

        result[0].y = 0;
        result[1].y = 0;
        result[2].y = 0;
        result[3].y = 0;

        return result;
    }


    
}
