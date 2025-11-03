using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class River : MonoBehaviour
{
    public int iSeed;
    float fForwardAmount = 40.0f; //how far forward the river moves each step of the random walk
    float fSideAmount = 15.0f; //how far to the side the river moves each step of the random walk
    Vector3 v3CurrentPoint;
    Vector3 v3Direction;
    public List<Vector3> listOfPoints;
    public GameObject goWater;
    public GameObject goGenerator;

    // Start is called before the first frame update
    void Start()
    {
        v3CurrentPoint = new Vector3(transform.position.x, 1000f, transform.position.z); //create first point at current position, height 1000 (points can be mapped to terrain after)
        listOfPoints.Add(v3CurrentPoint);
        StartWalk();
    }

    public void Setup(int seed, GameObject generator)
    {
        iSeed = seed;
        goGenerator = generator;
    }

    public void StartWalk()
    {
        bool finished = false;
        while (!finished)
        {
            //create random point
            //x^2 + y^2 = 30^2 = 900
            //y = sqrt(900-x^2)
            float x = Random.Range(transform.position.x - 40, transform.position.x + 40); //random x co-ord
            bool b = System.Convert.ToBoolean(Random.Range(0, 2)); //50/50 chance for y to be negative
            float y = transform.position.z + (Mathf.Sqrt(Mathf.Abs(1600 - Mathf.Pow(x, 2))) * (b ? -1 : 1)); //use x to find a y value on the circle

            //test point
            Vector3 test = new Vector3(x, 1000f, y);

            //if valid, rotate object accordingly. else, retry
            if (IsValid(v3CurrentPoint, test))
            {
                Vector3 dir = new Vector3(x, transform.position.y, y);
                transform.LookAt(dir);
                finished = true;
                //start walk
                Step();
            }
            else
            {
                if (goGenerator.GetComponent<WorldGenerator>())
                {
                    goGenerator.GetComponent<WorldGenerator>().GenerateRiver();
                }
                finished = true;
                Destroy(gameObject); //delete this
            }
        }
    }

    public void Step()
    {
        Vector3 next = new Vector3();
        //move forward
        next = v3CurrentPoint + (fForwardAmount * transform.forward);
        bool done = false;

        while(!done)
        {
            
            //move left/right
            int walk = OneDimensionalRandomWalk.Walk();
            if (walk == 1)
            {
                next += (fSideAmount * transform.right);
            }
            else if (walk == -1)
            {
                next -= (fSideAmount * transform.right);
            }
            //check if next point is valid
            if (IsValid(v3CurrentPoint, next))
            {

                v3CurrentPoint = next;
                listOfPoints.Add(v3CurrentPoint);

                //move forward
                next = v3CurrentPoint + (fForwardAmount * transform.forward);

                //if valid, check if next point is a source of water
                if (IsPointWater(v3CurrentPoint))
                {
                    //if water, end our river
                    Vector3[] river = listOfPoints.ToArray();
                    List<GameObject> riverParts = new List<GameObject>();
                    for (int i = 0; i < river.Length; i++)
                    {
                        RaycastHit hit;
                        if (Physics.Raycast(river[i], Vector3.down, out hit, 1000f))
                        {
                            GameObject water = Instantiate(goWater, hit.point, Quaternion.identity);
                            water.transform.parent = gameObject.transform;
                            if (i + 1 < river.Length)
                            {
                                RaycastHit hit2;
                                if (Physics.Raycast(river[i + 1], Vector3.down, out hit2, 1000f))
                                {
                                    water.transform.LookAt(hit2.point);
                                }
                            }
                            else
                            {
                                water.transform.LookAt(new Vector3(0, 0, 0));
                            }
                        }
                    }
                    done = true; //finish loop
                }
            }
        }
    }

    //If point is lower than the starting vector, the direction is a valid direction
    public bool IsValid(Vector3 start, Vector3 point)
    {
        Vector3 test1 = new Vector3(start.x, 1000f, start.z); //make sure given point is at y = 1000
        Vector3 test2 = new Vector3(point.x, 1000f, point.z);
        RaycastHit startHit, testHit;
        if (Physics.Raycast(test1, Vector3.down, out startHit, 1000f) && Physics.Raycast(test2, Vector3.down, out testHit, 1000f))
        {
            if (startHit.point.y > testHit.point.y) //if start height > point height
            {
                return true; //point is valid
            }
            else
            {
                return false; //is not valid
            }
        }
        else
        {
            return false; //one point is not on terrain
        }
    }

    //If point is in water, that is the end point of the river
    public bool IsPointWater(Vector3 point)
    {
        Vector3 test = new Vector3(point.x, 1000f, point.z); 
        RaycastHit hit;
        if (Physics.Raycast(test, Vector3.down, out hit, 1000f))
        {
            if (hit.transform.tag == "Water")
            {
                return true; //is water
            }
            else
            {
                return false; //not water
            }
        }
        else
        {
            return true; //not on terrain, end river
        }
    }
}
