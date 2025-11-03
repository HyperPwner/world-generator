using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class OneDimensionalRandomWalk
{
    public static int Walk()
    {
        //50% chance of direction
        int random = Random.Range(0, 100);
        if (random > 50)
        {
            return -1; //move left
        }
        else
        {
            return 1; //move right
        }
    }
}
