using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

//based on code available at: https://github.com/cybercritic/City-Generator
public class TownRenderer : MonoBehaviour
{
    private List<Segment> segments; //list of all road segments
    private float fRoadWidth; //width of road
    private float fIntersectionOffset; //offset of intersections
    public Material matRoad; //road material
    private MeshRenderer roadRenderer; //renders the road
    private MeshFilter roadFilter; //road's Mesh Filter

    public float fScale;
    public float fTiling;

    public GameObject intersections; //GameObject that stores intersections
    public List<Intersection> intersectionList;

    public static float sfRoadWidth; //static float of fRoadWidth

    public TownRenderer()
    {
        segments = new List<Segment>();
        intersectionList = new List<Intersection>();
    }

    public void ClearData()
    {
        segments = new List<Segment>();
        intersectionList = new List<Intersection>();

        //setup mesh filters
        roadFilter = this.GetComponent<MeshFilter>();
        roadFilter.mesh = new Mesh();

        intersections.GetComponent<MeshFilter>().mesh = new Mesh();
        intersections.GetComponent<MeshRenderer>().material = new Material(matRoad);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    //Add road segments
    public void AddRoadSegments(Segment segment)
    {
        //set road width and intersection
        fRoadWidth = 1.0f * fScale;
        fIntersectionOffset = 0.5f * fScale;

        sfRoadWidth = fRoadWidth;

        //setup mesh renderer
        roadRenderer = GetComponent<MeshRenderer>();
        roadRenderer.sharedMaterial = new Material(matRoad);

        AddSegmentQuad(segment);
        segments.Add(segment);
    }

    //Add intersection
    public void AddIntersection(Intersection input)
    {
        List<Vector3[]> interPoints = new List<Vector3[]>();
        foreach (Point point in input.points)
        {
            interPoints.Add(GetVerticeOffset(point, point.thisSegment.GetOtherPoint(point)));
        }

        //intersection already exists
        if (intersectionList.Exists(p => p.IsThisOne(input)))
            return;

        //add this intersection to existing
        intersectionList.Add(input);

        Mesh mesh = intersections.GetComponent<MeshFilter>().sharedMesh;

        //get mesh details
        List<int> triangles = mesh.vertexCount == 0 ? new List<int>() : new List<int>(mesh.triangles);
        List<Vector3> vertices = new List<Vector3>(mesh.vertices);
        List<Vector3> normals = new List<Vector3>(mesh.normals);
        List<Vector2> uvs = new List<Vector2>(mesh.uv);

        //get last triangle
        int last = vertices.Count - 1;

        List<Vector3> interVecs = new List<Vector3>();
        foreach (Vector3[] points in interPoints)
            interVecs.AddRange(points);

        Vector3 center = new Vector3(interVecs.Average(p => p.x), 0, interVecs.Average(p => p.z));

        IComparer<Vector3> comparer = new CircleSort(center);

        interVecs.Sort(comparer);

        interVecs.Reverse();

        interVecs.Add(interVecs[0]);


        for (int i = 0; i < interVecs.Count - 1; i++)
        {
            //create vertices
            Vector3 vertA = interVecs[i];
            Vector3 vertB = interVecs[i + 1];
            Vector3 vertC = center;

            //add vertices
            vertices.AddRange(new Vector3[] { vertA, vertB, vertC });

            //add triangles
            triangles.AddRange(new int[] { ++last, ++last, ++last });

            //add normals
            normals.AddRange(new Vector3[] { Vector3.up, Vector3.up, Vector3.up });

            //add uvs
            uvs.AddRange(new Vector2[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 0.5f) });
        }

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs.ToArray();
        //mesh.normals = normals.ToArray();
        mesh.RecalculateNormals();
    }


    private Vector3[] GetVerticeOffset(Point main, Point other)
    {
        Vector3[] result = new Vector3[2];

        //get the road start and end
        Vector3 pointA = new Vector3(main.v2Point.x, 0, main.v2Point.y);
        Vector3 pointB = new Vector3(other.v2Point.x, 0, other.v2Point.y);

        //adjust for intersection
        Vector3 segvec = (pointA - pointB).normalized;
        pointA -= segvec * fIntersectionOffset;
        pointB += segvec * fIntersectionOffset;

        //get perpendicular vector
        Vector3 per = Vector3.Cross(pointA - pointB, Vector3.down).normalized;

        //create result
        result[0] = pointA + per * (0.5f * fRoadWidth);
        result[1] = pointA - per * (0.5f * fRoadWidth);

        return result;
    }

    private void AddSegmentQuad(Segment segment)
    {
        Mesh mesh = roadFilter.sharedMesh;

        //get mesh details
        List<int> triangles = mesh.vertexCount == 0 ? new List<int>() : new List<int>(mesh.triangles);
        List<Vector3> vertices = new List<Vector3>(mesh.vertices);
        List<Vector3> normals = new List<Vector3>(mesh.normals);
        List<Vector2> uvs = new List<Vector2>(mesh.uv);

        //get last triangle
        int last = vertices.Count;

        //get the road start and end
        Vector3 pointA = new Vector3(segment.pointA.v2Point.x, 0, segment.pointA.v2Point.y);
        Vector3 pointB = new Vector3(segment.pointB.v2Point.x, 0, segment.pointB.v2Point.y);

        //adjust for intersection
        Vector3 segvec = (pointA - pointB).normalized;
        pointA -= segvec * fIntersectionOffset;
        pointB += segvec * fIntersectionOffset;

        //get perpendicular vector
        Vector3 per = Vector3.Cross(pointA - pointB, Vector3.down).normalized;

        //create vertices
        Vector3 vertTL = pointA + per * (0.5f * fRoadWidth);
        Vector3 vertTR = pointA - per * (0.5f * fRoadWidth);
        Vector3 vertBL = pointB + per * (0.5f * fRoadWidth);
        Vector3 vertBR = pointB - per * (0.5f * fRoadWidth);

        //add vertices
        vertices.AddRange(new Vector3[] { vertTL, vertTR, vertBL, vertBR });

        //add triangles
        triangles.AddRange(new int[] { last, last + 2, last + 1 });
        triangles.AddRange(new int[] { last + 1, last + 2, last + 3 });

        //add normals
        normals.AddRange(new Vector3[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up });

        //add uvs
        float length = Vector3.Distance(pointA, pointB) * fTiling;
        uvs.AddRange(new Vector2[] { new Vector2(0, length), new Vector2(1, length), new Vector2(0, 0), new Vector2(1, 0) });

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs.ToArray();
        //mesh.normals = vertices.ToArray();
        mesh.RecalculateNormals();
    }
}

//Circle Sort class
public class CircleSort : IComparer<Vector3>
{
    public Vector3 v3Center;

    public CircleSort(Vector3 center)
    {
        v3Center = center;
    }

    public int Compare(Vector3 a, Vector3 b)
    {
        float a1 = Mathf.Atan2(a.x - v3Center.x, a.z - v3Center.z) * Mathf.Rad2Deg;
        float a2 = Mathf.Atan2(b.x - v3Center.x, b.z - v3Center.z) * Mathf.Rad2Deg;

        a1 += a1 < 0 ? 360 : 0;
        a2 += a2 < 0 ? 360 : 0;

        int answer = a1 > a2 ? -1 : 1;

        return answer;
    }
}

//Intersection Struct
public struct Intersection
{
    public List<Point> points;

    public Intersection(List<Point> points)
    {
        this.points = points;
    }

    public bool IsThisOne(Intersection input)
    {
        int c = 0;
        foreach (Point p in input.points)
            if (this.points.Exists(f => f == p))
                c++;

        if (c == this.points.Count && c == input.points.Count)
            return true;

        return false;
    }
}
