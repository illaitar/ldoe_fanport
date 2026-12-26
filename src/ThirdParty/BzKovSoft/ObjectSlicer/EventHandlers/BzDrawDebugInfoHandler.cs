// PORTED_CLASS: BzKovSoft.ObjectSlicer.EventHandlers.BzDrawDebugInfoHandler
using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.EventHandlers
{
    [DisallowMultipleComponent]
    public class BzDrawDebugInfoHandler : MonoBehaviour, IBzObjectSlicedEvent
    {
        private Stopwatch _stopwatch;
        private int _vertexCount;
        private Queue<Matrix4x4> _lastPlaneTrs = new Queue<Matrix4x4>();
        private static string _drawText = "-";
        [SerializeField]
        private bool drawCenterOfMass;
        [SerializeField]
        private bool drawLastPlane;

        // PORTED_RVA: 0x95a9690
        public bool OnSlice(IBzMeshSlicer meshSlicer, Plane plane, object sliceData)
        {
            Quaternion rot = Quaternion.LookRotation(plane.normal);
            _lastPlaneTrs.Enqueue(Matrix4x4.TRS(plane.ClosestPointOnPlane(transform.position), rot, Vector3.one));
            if (_lastPlaneTrs.Count > 5)
            {
                _lastPlaneTrs.Dequeue();
            }
            _stopwatch = Stopwatch.StartNew();
            MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>();
            int vertexCount = 0;
            for (int i = 0; i < meshFilters.Length; i++)
            {
                vertexCount += meshFilters[i].sharedMesh.vertexCount;
            }
            _vertexCount = vertexCount;
            return true;
        }

        // PORTED_RVA: 0x95a996c
        public void ObjectSliced(GameObject original, GameObject[] resultObjects, BzSliceTryResult result, object sliceData)
        {
            _stopwatch.Stop();
            _drawText = _drawText + gameObject.name + ". VertCount: " + _vertexCount.ToString() + ". ms: " + _stopwatch.ElapsedMilliseconds.ToString() + Environment.NewLine;
            if (_drawText.Length > 1500)
            {
                _drawText = _drawText.Substring(_drawText.Length - 1000, 1000);
            }
        }

        // PORTED_RVA: 0x95a9bec
        private void OnDrawGizmosSelected()
        {
            if (drawCenterOfMass)
            {
                Rigidbody rb = GetComponent<Rigidbody>();
                if (rb == null)
                {
                    return;
                }
                Vector3 pos = transform.position + transform.TransformDirection(rb.centerOfMass);
                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(pos, 0.1f);
            }
            if (drawLastPlane)
            {
                Color32 color = Color.blue;
                color.a = 125;
                Gizmos.color = color;
                foreach (Matrix4x4 trs in _lastPlaneTrs)
                {
                    Gizmos.matrix = trs;
                    Gizmos.DrawCube(Vector3.zero, new Vector3(1f, 1f, 0.0001f));
                }
                Gizmos.matrix = Matrix4x4.identity;
                Gizmos.color = Color.white;
            }
        }

        // PORTED_RVA: 0x95a9f88
        private void OnGUI()
        {
            GUI.Label(new Rect(10f, 10f, 2000f, 2000f), _drawText);
        }

        // PORTED_RVA: 0x95aa024
        public BzDrawDebugInfoHandler()
        {
        }

        // PORTED_RVA: 0x95aa0ac
        static BzDrawDebugInfoHandler()
        {
        }
    }
}
