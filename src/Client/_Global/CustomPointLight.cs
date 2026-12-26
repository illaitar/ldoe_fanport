// PORTED_CLASS: CustomPointLight
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using UnityEngine;

public class CustomPointLight : MonoBehaviour
{
    public int RoomIndex;
    [Space]
    public bool Animated;
    public bool On = true;
    public float Radius = 5f;
    public float Intensity = 1f;
    public Color Color = Color.white;
    [HideInInspector]
    public Vector3 Position;
    [Space]
    public bool IsDirty;
    [Space]
    public Color ColorAlt = Color.red;
    [HideInInspector]
    public List<BakeMeshContainer> MeshesInRange = new List<BakeMeshContainer>();

    // PORTED_RVA: 0x44c6774
    public CustomPointLight()
    {
    }
}
