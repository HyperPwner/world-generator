using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Forest : MonoBehaviour
{
    public float fRadius;
    public Vector2 v2RegionSize;
    public int iRejectionSamples = 30;

    List<Vector2> points;

    public GameObject goTree1;
    public GameObject goTree2;
    public GameObject goTree3;

    public Terrain terrain;

    int iSeed;

    public enum TREE_TYPE
    {
        Broadleaf,
        Connifer,
        Palm
    }

    public TREE_TYPE eTreeType;

    public void Setup(int size, TREE_TYPE type, int seed)
    {
        v2RegionSize = new Vector2(size, size);
        eTreeType = type;
        iSeed = seed;
    }

    // Start is called before the first frame update
    void Start()
    {
        fRadius = Random.Range(12.0f, 20.0f);
        Random.InitState(iSeed);
        Generate();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Generate()
    {
        points = PoissonDiscSampling.GeneratePoints(fRadius, v2RegionSize, iRejectionSamples);

        if (points != null)
        {
            foreach (Vector2 point in points)
            {
                RaycastHit hit;
                Vector3 start = new Vector3((gameObject.transform.position.x + point.x), 1000, (gameObject.transform.position.z + point.y));

                if (Physics.Raycast(start, Vector3.down, out hit, 1000f))
                {
                    if (hit.transform.tag == "Land")
                    {
                        switch (eTreeType)
                        {
                            case TREE_TYPE.Broadleaf:
                                Instantiate(goTree1, hit.point, Quaternion.Euler(0, Random.Range(0, 360), 0), gameObject.transform);
                                break;
                            case TREE_TYPE.Connifer:
                                Instantiate(goTree2, hit.point, Quaternion.Euler(0, Random.Range(0, 360), 0), gameObject.transform);
                                break;
                            case TREE_TYPE.Palm:
                                Instantiate(goTree3, hit.point, Quaternion.Euler(0, Random.Range(0, 360), 0), gameObject.transform);
                                break;
                        }
                    }
                }
            }
        }

        
    }
}
