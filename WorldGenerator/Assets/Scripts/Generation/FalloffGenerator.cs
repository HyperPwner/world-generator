using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Based on code found here: https://github.com/SebLague/Procedural-Landmass-Generation/tree/master/Proc%20Gen%20E11

public static class FalloffGenerator
{
    public static float[,] GenerateFalloffMap(int size, float b) //edit to include width/height
    {
        float[,] map = new float[size, size];

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                float x = ((i / (float)size) * 2) - 1;
                float y = ((j / (float)size) * 2) - 1;

                float value = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
                map[i, j] = Evaluate(value, b);
            }
        }
        return map;
    }

    static float Evaluate(float value, float b)
    {
        float a = 3;

        return Mathf.Pow(value, a) / (Mathf.Pow(value, a) + Mathf.Pow((b - b * value), a));
    }
}
