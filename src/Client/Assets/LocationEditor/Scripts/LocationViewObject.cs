// PORTED_CLASS: Assets.LocationEditor.Scripts.LocationViewObject
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game;
using UnityEngine;

namespace Assets.LocationEditor.Scripts
{
    public class LocationViewObject : MonoBehaviour
    {
        public string Id;
        public string RequirementId;
        public bool Morph;
        public string PlayerRequirementId;
        public ControllerBase Controller;
        [Space]
        public LocationViewObjectCategory Category;
        public LocationViewObjectType Type;
        [Space]
        public bool ShowViewZone;
        public float ViewZoneRadius;
        public float ViewZoneAngle;
        [Space]
        public GameObject GameObject;
        public Transform Transform;
        [Space]
        public Vector2 RotationRange;
        public Vector2 ScaleRange = Vector2.one;
        [Space]
        public float PlaceHeight;
        public bool FixedPosition = true;
        public bool FixedRotation = true;
        public bool FixedScale = true;
        [Space]
        public float GridHeight;
        public LocationViewBuilderCoords GridSize = new LocationViewBuilderCoords(1, 1);
        public bool ViewObstacle = true;
        public bool LightObstacle = true;
        public Vector3 LabelOffset3D = Vector3.up;
        public float LabelOffsetHeight;
        public Vector3 PreviewRotation = new Vector3(30f, 30f, 0f);
        public PreviewIconType PreviewIconType;
        [Space]
        public LocationViewController LocationViewController;
        public string ObjectName;
        public LocationViewBuilderCoords Coords;
        public LocationViewBuilderCoords ChunkCoords;
        [Space]
        public float Yaw;
        public float YawRound;
        public bool WallDirectionAxisX;
        [Space]
        public bool SceneViewFocused;

        // PORTED_RVA: 0x53d303c
        public void Awake()
        {
            if (Application.isPlaying)
            {
                Destroy(this);
            }
        }

        // PORTED_RVA: 0x53d30d0
        public LocationViewObject()
        {
        }
    }
}
