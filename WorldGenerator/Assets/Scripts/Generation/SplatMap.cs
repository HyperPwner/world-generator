using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

//Based on code available at: https://alastaira.wordpress.com/2013/11/14/procedural-terrain-splatmapping/

public class SplatMap : MonoBehaviour
{
    public void AssignSplatMap(Terrain terrain, float waterHeight)
    {
        TerrainData terrainData = terrain.terrainData;

        float[,,] splatmapData = new float[terrainData.alphamapWidth, terrainData.alphamapHeight, terrainData.alphamapLayers];

        for (int y = 0; y < terrainData.alphamapHeight; y++)
        {
            for (int x = 0; x < terrainData.alphamapWidth; x++)
            {
                float x01 = (float)x / (float)terrainData.alphamapWidth;
                float y01 = (float)y / (float)terrainData.alphamapHeight;

                float height = terrainData.GetHeight(Mathf.RoundToInt(y01 * terrainData.heightmapHeight), Mathf.RoundToInt(x01 * terrainData.heightmapWidth));

                float steepness = terrainData.GetSteepness(y01, x01);

                float[] splatWeights = new float[terrainData.alphamapLayers];

                //SplatMap Rules

                //constant influence at a set value (e.g. rock)
                splatWeights[0] = 0.4f;

                //stronger at lower values (e.g. sand)
                splatWeights[1] = Mathf.Clamp01(((waterHeight + 15) - height));

                //stronger on flatter terrain (e.g. grass)
                splatWeights[2] = 1.0f - Mathf.Clamp01(steepness * steepness / (terrainData.heightmapHeight / 0.8f));

                //calculate normalization factor from sum of splatWeights
                float z = splatWeights.Sum();

                //loop through all textures
                for (int i = 0; i < terrainData.alphamapLayers; i++)
                {

                    //normalize splatWeights
                    splatWeights[i] /= z;

                    //assign to splatmap
                    splatmapData[x, y, i] = splatWeights[i];
                }
            }
        }
        //assign splatmap to terrain
        terrainData.SetAlphamaps(0, 0, splatmapData);
    }
}
