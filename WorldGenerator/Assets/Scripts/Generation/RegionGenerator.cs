using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class RegionGenerator : MonoBehaviour
{
    public List<GameObject> Capitals;
    public GameObject goRegion;

    public void Generate(List<GameObject> listOfTowns, int numOfRegions)
    {
        for (int i = 0; i < numOfRegions; i++)
        {
            //Get random town to set as capital (change to size based)
            Capitals.Add(listOfTowns.ToArray()[Random.Range(0, listOfTowns.Count)]);
        }

        //Find out how many towns each capital can cover
        int townsPerRegion = listOfTowns.Count / numOfRegions;

        //Get closest towns (making sure they aren't a capital)
        foreach (GameObject capital in Capitals)
        {
            GameObject region = Instantiate(goRegion, capital.transform.position, Quaternion.identity);
            region.transform.parent = gameObject.transform;

            if (region.GetComponent<Region>() && capital.GetComponent<Town>())
            {
                region.GetComponent<Region>().v3Capital = capital.transform.position;
                region.GetComponent<Region>().goTowns.Add(capital);
                capital.GetComponent<Town>().bInRegion = true;
                capital.GetComponent<Town>().bCapital = true;
            }

            listOfTowns = listOfTowns.OrderBy(town => Vector3.Distance(capital.transform.position, town.transform.position)).ToList();
            foreach(GameObject town in listOfTowns)
            {
                //make sure capital hasn't hit limit of towns
                if (region.GetComponent<Region>().goTowns.Count < townsPerRegion
                    && town.transform.position != capital.transform.position
                    && !town.GetComponent<Town>().bCapital
                    && !town.GetComponent<Town>().bInRegion)
                {
                    //add to region
                    if (region.GetComponent<Region>())
                    {
                        region.GetComponent<Region>().goTowns.Add(town);
                        town.GetComponent<Town>().bInRegion = true;
                    }
                }
            }
            //start region generation
            if (region.GetComponent<Region>())
            {
                region.GetComponent<Region>().Generate();
            }
        }
    }
}
