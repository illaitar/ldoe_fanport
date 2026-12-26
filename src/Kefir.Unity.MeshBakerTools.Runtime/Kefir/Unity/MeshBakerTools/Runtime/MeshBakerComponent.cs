// PORTED_CLASS: Kefir.Unity.MeshBakerTools.Runtime.MeshBakerComponent
using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Kefir.Unity.MeshBakerTools.Runtime
{
    public class MeshBakerComponent : MonoBehaviour
    {
        // PORTED_RVA: 0x8c59a98
        // PORTED_RVA: 0x8c59b48
        public event Action<float> Completed;

        public bool bakeOnStart;
        public bool destroyInsteadOfDisable;
        public Vector2Int atlasSize = new Vector2Int(1024, 1024);
        public AtlasCompression atlasCompression;
        public List<BakeSet> bakeSets = new List<BakeSet>();

        // PORTED_RVA: 0x8c5a208
        public MeshBakerComponent()
        {
        }

        // PORTED_RVA: 0x8c59bf8
        private void OnDrawGizmosSelected()
        {
            foreach (BakeSet bakeSet in bakeSets)
            {
                Gizmos.color = new Color(0f, 0f, 0.8f, 1f);
                Gizmos.DrawWireCube(bakeSet.setBounds.center, bakeSet.setBounds.size);
            }
        }

        // PORTED_RVA: 0x8c59d70
        private void Awake()
        {
            if (bakeOnStart)
            {
                Bake();
            }
        }

        // PORTED_RVA: 0x8c59ecc
        private void OnDestroy()
        {
            for (int i = 0; i < bakeSets.Count; i++)
            {
                if ((bool)bakeSets[i].bakedObject)
                {
                    MeshFilter meshFilter = bakeSets[i].bakedObject.GetComponent<MeshFilter>();
                    if ((bool)meshFilter)
                    {
                        UnityEngine.Object.Destroy(meshFilter.mesh);
                    }

                    UnityEngine.Object.DestroyImmediate(bakeSets[i].bakedObject);
                }
            }
        }

        // PORTED_RVA: 0x8c59d80
        public void Bake()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            for (int i = 0; i < bakeSets.Count; i++)
            {
                MeshBaker.Bake(atlasSize, atlasCompression, destroyInsteadOfDisable, bakeSets[i], gameObject, 0);
            }

            stopwatch.Stop();
            Completed?.Invoke(stopwatch.ElapsedMilliseconds);
        }

        // PORTED_RVA: 0x8c5a03c
        public void Cleanup()
        {
            if (Application.isPlaying)
            {
                return;
            }

            for (int i = 0; i < bakeSets.Count; i++)
            {
                if ((bool)bakeSets[i].bakedObject)
                {
                    UnityEngine.Object.DestroyImmediate(bakeSets[i].bakedObject);
                }
            }

            for (int i = 0; i < bakeSets.Count; i++)
            {
                for (int j = 0; j < bakeSets[i].rendererSetups.Count; j++)
                {
                    bakeSets[i].rendererSetups[j].renderer.gameObject.SetActive(true);
                }
            }
        }
    }
}
