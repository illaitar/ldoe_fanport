// PORTED_CLASS: MB3_BatchPrefabBaker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using DigitalOpus.MB.Core;
using UnityEngine;

public class MB3_BatchPrefabBaker : MonoBehaviour
{
    [Serializable]
    public class MB3_PrefabBakerRow
    {
        public GameObject sourcePrefab;
        public GameObject resultPrefab;

        // PORTED_RVA: 0x8ccc778
        public MB3_PrefabBakerRow()
        {
        }
    }

    public MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;
    public MB3_PrefabBakerRow[] prefabRows = new MB3_PrefabBakerRow[0];
    public string outputPrefabFolder = "";

    // PORTED_RVA: 0x8ccc678
    public void CreateSourceAndResultPrefabInstances()
    {
        Debug.LogError("Cannot be used outside the editor");
    }

    // PORTED_RVA: 0x8ccc6e0
    public MB3_BatchPrefabBaker()
    {
    }
}
