// PORTED_CLASS: Assets.Core.Game.GlobalMap.Road.RoadController
using Extensions;

namespace Assets.Core.Game.GlobalMap.Road
{
    public class RoadController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.HeaderAttribute("---The last available MapBorder will be shown---")]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.GlobalMap.Road.MapBorder> MapBorders;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.LineRenderer WalkLineRenderer;
        public global::UnityEngine.LineRenderer RunLineRenderer;
        private global::Assets.Core.Game.GlobalMap.Road.MapBorder _mapBorderCurrent;

        // PORTED_RVA: 0x483dc9c
        // PORTED_RVA: 0x483dca4
        public global::UnityEngine.Vector3[] Positions { get; private set; }

        // PORTED_RVA: 0x4838a50
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            global::Assets.Core.Game.GlobalMap.GlobalMapPoint.TiersViewDescription tiersViewDescription = new global::Assets.Core.Game.GlobalMap.GlobalMapPoint.TiersViewDescription(manager.References.ContentViews["tiers"].ParamsNode);
            int lastAvailableIndex = 0;
            for (int i = 0; i < MapBorders.Count; i++)
            {
                global::Assets.Core.Game.GlobalMap.Road.MapBorder mapBorder = MapBorders[i];
                global::Assets.Core.Game.GlobalMap.GlobalMapPoint.TierViewDescription tierDesc = tiersViewDescription.Tiers[mapBorder.TierId];
                if (manager.References.Requirements[tierDesc.RequirementId].Requirement.Check(manager.Player, null))
                {
                    lastAvailableIndex = i;
                }
                mapBorder.Root.SetSafeActive(false);
            }
            _mapBorderCurrent = MapBorders[lastAvailableIndex];
            _mapBorderCurrent.Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x483dcac
        public void Generate(global::UnityEngine.Vector2 from, global::UnityEngine.Vector2 to, float signA, float signB, bool isRun)
        {
            global::UnityEngine.Vector3 start = new global::UnityEngine.Vector3(from.x, 0f, from.y);
            global::UnityEngine.Vector3 end = new global::UnityEngine.Vector3(to.x, 0f, to.y);
            global::UnityEngine.Vector3 delta = end - start;
            float distance = delta.magnitude;
            global::UnityEngine.Vector3 perp = global::UnityEngine.Quaternion.Euler(0f, 90f, 0f) * delta.normalized;
            global::UnityEngine.Vector3 mid = global::Assets.Core.Any.Tween.SplineAnimation.LineMiddle(start, end);
            global::UnityEngine.Vector3 q1 = global::Assets.Core.Any.Tween.SplineAnimation.LineMiddle(start, mid);
            global::UnityEngine.Vector3 q3 = global::Assets.Core.Any.Tween.SplineAnimation.LineMiddle(mid, end);
            int steps = (int)(distance / 0.2f);
            global::System.Collections.Generic.List<global::UnityEngine.Vector3> splinePoints = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
            if (steps - 1 >= 2)
            {
                float amplitude = (distance + distance) / 10f;
                global::UnityEngine.Vector3 first = q1 + perp * amplitude * signA;
                global::UnityEngine.Vector3 second = q3 + perp * amplitude * signB;
                for (int i = 1; i < steps - 1; i++)
                {
                    splinePoints.Add(global::Assets.Core.Any.Tween.SplineAnimation.CubicSplineDraw3D(start, first, second, end, (float)i / (float)steps));
                }
            }
            splinePoints.Add(end);
            global::System.Collections.Generic.List<global::UnityEngine.Vector3> validPoints = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
            foreach (global::UnityEngine.Vector3 point in splinePoints)
            {
                if (!_mapBorderCurrent.Collider.Raycast(new global::UnityEngine.Ray(new global::UnityEngine.Vector3(point.x, 10f, point.z), global::UnityEngine.Vector3.down), out global::UnityEngine.RaycastHit _, 100f))
                {
                    validPoints.Clear();
                    global::UnityEngine.AI.NavMeshPath navMeshPath = new global::UnityEngine.AI.NavMeshPath();
                    if (global::UnityEngine.AI.NavMesh.CalculatePath(start, end, -1, navMeshPath))
                    {
                        validPoints.AddRange(navMeshPath.corners);
                    }
                    else
                    {
                        validPoints.Add(start);
                        validPoints.Add(end);
                    }
                    break;
                }
                validPoints.Add(new global::UnityEngine.Vector3(point.x, 0.15f, point.z));
            }
            Positions = validPoints.ToArray();
            WalkLineRenderer.positionCount = validPoints.Count;
            WalkLineRenderer.SetPositions(Positions);
            RunLineRenderer.positionCount = validPoints.Count;
            RunLineRenderer.SetPositions(Positions);
            SetState(isRun);
        }

        // PORTED_RVA: 0x4839488
        public void SetState(bool isRun)
        {
            RunLineRenderer.enabled = isRun;
            WalkLineRenderer.enabled = !isRun;
        }

        // PORTED_RVA: 0x4839610
        public void Clear()
        {
            RunLineRenderer.enabled = false;
            RunLineRenderer.positionCount = 0;
            WalkLineRenderer.enabled = false;
            WalkLineRenderer.positionCount = 0;
        }

        // PORTED_RVA: 0x483e5ec
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x483e5f0
        public RoadController()
        {
        }
    }
}
