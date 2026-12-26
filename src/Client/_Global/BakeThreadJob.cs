// PORTED_CLASS: BakeThreadJob
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Core;
using UnityEngine;

public class BakeThreadJob : ThreadedJob
{
    private readonly List<CustomPointLight> _customPointLightsToBake;
    private readonly List<BakeMeshContainer> _newMeshesContainer;
    private readonly bool _useColorAlt;

    // PORTED_RVA: 0x44c472c
    public BakeThreadJob(List<CustomPointLight> customPointLightsToBake, List<BakeMeshContainer> newMeshesContainer, bool useColorAlt)
    {
        _customPointLightsToBake = customPointLightsToBake;
        _newMeshesContainer = newMeshesContainer;
        _useColorAlt = useColorAlt;
    }

    // PORTED_RVA: 0x44c4784
    public void BakeColorToMesh(bool inited = true)
    {
        if (_customPointLightsToBake.Count == 0)
        {
            return;
        }

        for (int i = 0; i < _newMeshesContainer.Count; i++)
        {
            for (int v = 0; v < _newMeshesContainer[i].VertexList.Count; v++)
            {
                BakeMeshContainer mesh = _newMeshesContainer[i];
                if (!inited || (mesh.Visible && (mesh.NeedUpdate || mesh.IsDirty)))
                {
                    mesh.ColorsList[v].r = 0f;
                    mesh.ColorsList[v].g = 0f;
                    mesh.ColorsList[v].b = 0f;
                }
            }
        }

        for (int i = 0; i < _customPointLightsToBake.Count; i++)
        {
            if (!_customPointLightsToBake[i].On)
            {
                continue;
            }

            for (int m = 0; m < _customPointLightsToBake[i].MeshesInRange.Count; m++)
            {
                CustomPointLight light = _customPointLightsToBake[i];
                if (inited)
                {
                    BakeMeshContainer mesh = light.MeshesInRange[m];
                    if (!mesh.Visible || (!mesh.NeedUpdate && !mesh.IsDirty))
                    {
                        continue;
                    }
                }

                BakeColors(m, light, light.Position, light.Radius, light.Intensity, _useColorAlt ? light.ColorAlt : light.Color);
            }
        }
    }

    // PORTED_RVA: 0x44c4a54
    public void BakeColors(int m, CustomPointLight light, Vector3 lightToBakePosition, float radius, float intensity, Color color)
    {
        for (int v = 0; v < light.MeshesInRange[m].VertexList.Count; v++)
        {
            BakeMeshContainer mesh = light.MeshesInRange[m];
            Vector3 worldPos = mesh.LocalMatrix.MultiplyPoint3x4(mesh.VertexList[v]);
            Vector3 toLight = lightToBakePosition - worldPos;
            float sqrDist = toLight.sqrMagnitude;
            if (sqrDist <= 1e-6f)
            {
                sqrDist = 1e-6f;
            }

            float invDist = 1f / Mathf.Sqrt(sqrDist);
            Vector3 lightDir = (toLight * invDist).normalized;
            Vector3 worldNormal = (mesh.TransformRotation * mesh.NormalsList[v]).normalized;
            float ndl = Mathf.Max(0f, Vector3.Dot(lightDir, worldNormal));
            float atten = 1f / (25f / (radius * radius) * sqrDist + 1f) * ndl * intensity;
            mesh.ColorsList[v].r += color.r * atten;
            mesh.ColorsList[v].g += color.g * atten;
            mesh.ColorsList[v].b += color.b * atten;
        }
    }

    // PORTED_RVA: 0x44c4e74
    protected override void ThreadFunction()
    {
        BakeColorToMesh(true);
    }
}
