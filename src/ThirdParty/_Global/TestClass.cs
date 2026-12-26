// PORTED_CLASS: TestClass
using System;
using UnityEngine;

[Serializable]
public class TestClass
{
    public string myString;
    public GameObject go;
    public string go_id;
    public Vector3 somePosition;
    public Color color;
    public int[] myArray = new int[] { 2, 43, 12 };

    // PORTED_RVA: 0x954f5ec
    public TestClass()
    {
    }
}
