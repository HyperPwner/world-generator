using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Region : MonoBehaviour
{
    public Vector3 v3Capital;
    public List<GameObject> goTowns;
    public GameObject goInfluence;
    public Material material;
    public float fCapitalMult;
    public float fTownMult;

    public void Generate()
    {
        //Random colour
        Color colour = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
        colour.a = 0.1f;

        //set material colour
        Material newMaterial = new Material(material);
        newMaterial.color = colour;

        //repeat for all towns
        foreach (GameObject town in goTowns)
        {
            //create "influence" area
            GameObject influence = Instantiate(goInfluence, town.transform.position, Quaternion.identity);
            //resize area
            float multiplier = town.GetComponent<Town>().bCapital ? fCapitalMult : fTownMult;
            influence.transform.localScale = new Vector3(town.GetComponent<Town>().fSize * multiplier, 1000, town.GetComponent<Town>().fSize * multiplier);
            influence.transform.position = new Vector3(influence.transform.position.x, 500, influence.transform.position.z);
            //set material colour
            influence.GetComponent<MeshRenderer>().material = newMaterial;
            influence.transform.parent = gameObject.transform;

            //fill gaps
            //get midpoint between town and capital
            if (!town.GetComponent<Town>().bCapital)
            {
                Vector3 midpoint = new Vector3((influence.transform.position.x + v3Capital.x) / 2, 500, (influence.transform.position.z + v3Capital.z) / 2);
                GameObject gapFill = Instantiate(goInfluence, midpoint, Quaternion.identity);
                //rotate object
                gapFill.transform.LookAt(influence.transform.position, Vector3.up);
                //get distance between town and capital
                float distance = Vector3.Distance(new Vector3(v3Capital.x, 500, v3Capital.z), influence.transform.position);
                //resize gap filler
                gapFill.transform.localScale = new Vector3(300, 1000, distance);
                gapFill.GetComponent<MeshRenderer>().material = newMaterial;
                gapFill.name = "Gap Filler";
                gapFill.transform.parent = gameObject.transform;
            }
        }
    }
}
