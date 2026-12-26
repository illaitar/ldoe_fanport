// PORTED_CLASS: Assets.CharactersPushOutController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Characters;
using Assets.PushOutFilterComponents;
using UnityEngine;
using UnityEngine.AI;

namespace Assets
{
    public class CharactersPushOutController : MonoBehaviour
    {
        private sealed class PushOutState
        {
            public CharacterModel CharacterModel { get; }
            public Collider CharacterCollider { get; }
            public Vector3 LastPosition { get; private set; }
            public float StillTime { get; set; }

            // PORTED_RVA: 0x53c7b20
            public PushOutState(CharacterModel characterModel, Collider characterCollider)
            {
                CharacterModel = characterModel;
                CharacterCollider = characterCollider;
                LastPosition = characterModel.Position;
            }

            // PORTED_RVA: 0x53c7b8c
            public void Reset(Vector3 position)
            {
                LastPosition = position;
                StillTime = 0f;
            }
        }

        [Tooltip("Collider that characters are pushed out of.")]
        [SerializeField]
        private BoxCollider _obstacleCollider;
        [Tooltip("Filter that selects which avatar types can be pushed out by this controller.")]
        [SerializeField]
        private BaseAvatarsPushOutFilterComponent _pushOutFilter;
        [Tooltip("How long a character must stay almost still inside the trigger before being pushed out.")]
        [SerializeField]
        private float _pushOutDelay = 1f;
        [Tooltip("Maximum horizontal movement allowed while accumulating push-out delay.")]
        [SerializeField]
        private float _movementThreshold = 0.01f;
        [Tooltip("If enabled, the character is not pushed out when no valid NavMesh position is found. Don't turn on for transport - player can't get on it when NPC is inside.")]
        [SerializeField]
        private bool _skipPushOutWhenNavMeshPositionNotFound;
        [Tooltip("World-space step used when searching for a valid NavMesh point along the obstacle collider side.")]
        [SerializeField]
        private float _navMeshSearchStep = 0.5f;
        private readonly Dictionary<Collider, PushOutState> _pushOutStates = new Dictionary<Collider, PushOutState>();
        private const int XAxis = 0;
        private const int ZAxis = 2;
        private const float MinNavMeshSearchStep = 0.1f;
        private const float MinObstacleColliderSize = 0.001f;
        private const float NavMeshSearchDebugDuration = 10f;
        private const float NavMeshSearchDebugPointSize = 0.2f;
        private const float NavMeshYPosition = 0.05f;

        // PORTED_RVA: 0x53c77d4
        private void OnTriggerEnter(Collider other)
        {
            TryGetPushOutState(other, out _);
        }

        // PORTED_RVA: 0x53c795c
        private void OnTriggerStay(Collider other)
        {
            if (TryGetPushOutState(other, out PushOutState pushOutState))
            {
                UpdatePushOutState(pushOutState);
            }
        }

        // PORTED_RVA: 0x53c7ac8
        private void OnTriggerExit(Collider other)
        {
            _pushOutStates.Remove(other);
        }

        // PORTED_RVA: 0x53c77e8
        private bool TryGetPushOutState(Collider other, out PushOutState pushOutState)
        {
            if (_pushOutStates.TryGetValue(other, out pushOutState))
            {
                return true;
            }

            if (other.TryGetComponent(out DoorTriggerController doorTrigger)
                && doorTrigger.Inited
                && !doorTrigger.CharacterModel.IsDead
                && _pushOutFilter.CheckAvatarByFilter(doorTrigger.CharacterModel.AvatarDescription))
            {
                pushOutState = new PushOutState(doorTrigger.CharacterModel, other);
                _pushOutStates.Add(other, pushOutState);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x53c7990
        private void UpdatePushOutState(PushOutState pushOutState)
        {
            Vector3 currentPos = pushOutState.CharacterModel.Position;
            float dx = currentPos.x - pushOutState.LastPosition.x;
            float dz = currentPos.z - pushOutState.LastPosition.z;
            if (dx * dx + dz * dz <= _movementThreshold * _movementThreshold)
            {
                pushOutState.StillTime += Time.deltaTime;
                if (pushOutState.StillTime < _pushOutDelay)
                {
                    return;
                }

                if (TryGetPushOutPosition(pushOutState.CharacterModel, pushOutState.CharacterCollider, out Vector3 pushOutPosition))
                {
                    pushOutState.CharacterModel.SetPosition(pushOutPosition, true, false, true);
                    pushOutState.Reset(pushOutState.CharacterModel.Position);
                    return;
                }
            }

            pushOutState.Reset(currentPos);
        }

        // PORTED_RVA: 0x53c7b9c
        private bool TryGetPushOutPosition(CharacterModel characterModel, Collider characterCollider, out Vector3 pushOutPosition)
        {
            pushOutPosition = characterModel.Position;
            if (!TryGetPositionOutsideCollider(characterModel, characterCollider, out Vector3 outsidePosition))
            {
                return false;
            }

            if (TryGetPositionOnNavMesh(characterModel, outsidePosition, out Vector3 navMeshPosition))
            {
                pushOutPosition = navMeshPosition;
                return true;
            }

            if (_skipPushOutWhenNavMeshPositionNotFound)
            {
                return false;
            }

            pushOutPosition = outsidePosition;
            return true;
        }

        // PORTED_RVA: 0x53c7c64
        private bool TryGetPositionOutsideCollider(CharacterModel characterModel, Collider characterCollider, out Vector3 pushOutPosition)
        {
            pushOutPosition = Vector3.zero;
            Vector3 characterPos = characterModel.Position;
            if (!Physics.ComputePenetration(
                    characterCollider,
                    characterPos,
                    Quaternion.identity,
                    _obstacleCollider,
                    _obstacleCollider.transform.position,
                    _obstacleCollider.transform.rotation,
                    out Vector3 direction,
                    out float distance))
            {
                return false;
            }

            float minDistSqr = characterModel.Bounds.size.sqrMagnitude * 0.0625f;
            if (distance * distance < minDistSqr)
            {
                return false;
            }

            pushOutPosition = characterPos + direction * distance;
            pushOutPosition.y = characterPos.y;
            return (pushOutPosition - characterPos).sqrMagnitude >= minDistSqr;
        }

        // PORTED_RVA: 0x53c7eac
        private bool TryGetPositionOnNavMesh(CharacterModel characterModel, Vector3 sourcePosition, out Vector3 positionOnNavMesh)
        {
            if (TrySamplePositionOnNavMesh(characterModel, sourcePosition, sourcePosition.y, out positionOnNavMesh))
            {
                return true;
            }

            if (TryGetPositionAlongColliderOnNavMesh(characterModel, sourcePosition, out positionOnNavMesh))
            {
                return true;
            }

            positionOnNavMesh = sourcePosition;
            return false;
        }

        // PORTED_RVA: 0x53c7f28
        private bool TrySamplePositionOnNavMesh(CharacterModel characterModel, Vector3 sourcePosition, float worldY, out Vector3 positionOnNavMesh)
        {
            Vector3 samplePos = new Vector3(sourcePosition.x, NavMeshYPosition, sourcePosition.z);
            if (NavMesh.SamplePosition(samplePos, out NavMeshHit hit, NavMeshYPosition, characterModel.AvatarDescription.AreaMask))
            {
                positionOnNavMesh = new Vector3(hit.position.x, worldY, hit.position.z);
                return true;
            }

            positionOnNavMesh = samplePos;
            return false;
        }

        // PORTED_RVA: 0x53c7fc8
        private bool TryGetPositionAlongColliderOnNavMesh(CharacterModel characterModel, Vector3 sourcePosition, out Vector3 positionOnNavMesh)
        {
            Transform obstacleTransform = _obstacleCollider.transform;
            Vector3 localPos = obstacleTransform.InverseTransformPoint(sourcePosition);
            Vector3 center = _obstacleCollider.center;
            Vector3 size = _obstacleCollider.size;
            float scaleX = GetWorldScaleByLocalAxis(obstacleTransform, XAxis);
            float scaleZ = GetWorldScaleByLocalAxis(obstacleTransform, ZAxis);
            if (scaleX * size.x * 0.5f >= MinObstacleColliderSize && scaleZ * size.z * 0.5f >= MinObstacleColliderSize)
            {
                bool useZAsPushAxis = Mathf.Abs((localPos.x - center.x) / (size.x * 0.5f)) < Mathf.Abs((localPos.z - center.z) / (size.z * 0.5f));
                int pushOutAxis = useZAsPushAxis ? ZAxis : XAxis;
                int searchAxis = useZAsPushAxis ? XAxis : ZAxis;
                float axisDelta = useZAsPushAxis ? localPos.z - center.z : localPos.x - center.x;
                float pushOutAxisSign = axisDelta >= 0f ? 1f : -1f;
                float startSearchPos = GetAxis(localPos, searchAxis);
                float outsideOffsetWorld = GetOutsideOffsetWorld(localPos, pushOutAxis, pushOutAxisSign);
                if (TryGetPositionOnColliderSide(characterModel, localPos, pushOutAxis, pushOutAxisSign, searchAxis, startSearchPos, outsideOffsetWorld, sourcePosition.y, out positionOnNavMesh)
                    || TryGetPositionAroundColliderPerimeter(characterModel, localPos, pushOutAxis, pushOutAxisSign, searchAxis, outsideOffsetWorld, sourcePosition.y, out positionOnNavMesh))
                {
                    return true;
                }
            }

            positionOnNavMesh = sourcePosition;
            return false;
        }

        // PORTED_RVA: 0x53c86d4
        private bool TryGetPositionAroundColliderPerimeter(
            CharacterModel characterModel,
            Vector3 localSourcePosition,
            int pushOutAxis,
            float pushOutAxisSign,
            int searchAxis,
            float outsideOffsetWorld,
            float worldY,
            out Vector3 positionOnNavMesh)
        {
            float searchDelta = GetAxis(localSourcePosition, searchAxis) - GetAxis(_obstacleCollider.center, searchAxis);
            float firstSideSign = searchDelta >= 0f ? 1f : -1f;
            float pushAxisStart = GetAxis(localSourcePosition, pushOutAxis);

            if (TryGetPositionOnColliderSide(characterModel, localSourcePosition, searchAxis, firstSideSign, pushOutAxis, pushAxisStart, outsideOffsetWorld, worldY, out positionOnNavMesh))
            {
                return true;
            }

            if (TryGetPositionOnColliderSide(characterModel, localSourcePosition, searchAxis, -firstSideSign, pushOutAxis, pushAxisStart, outsideOffsetWorld, worldY, out positionOnNavMesh))
            {
                return true;
            }

            float searchAxisStart = GetAxis(localSourcePosition, searchAxis);
            if (TryGetPositionOnColliderSide(characterModel, localSourcePosition, pushOutAxis, -pushOutAxisSign, searchAxis, searchAxisStart, outsideOffsetWorld, worldY, out positionOnNavMesh))
            {
                return true;
            }

            positionOnNavMesh = Vector3.zero;
            return false;
        }

        // PORTED_RVA: 0x53c83b4
        private bool TryGetPositionOnColliderSide(
            CharacterModel characterModel,
            Vector3 localSourcePosition,
            int sideAxis,
            float sideSign,
            int searchAxis,
            float startSearchAxisPosition,
            float outsideOffsetWorld,
            float worldY,
            out Vector3 positionOnNavMesh)
        {
            Transform obstacleTransform = _obstacleCollider.transform;
            float sideScale = GetWorldScaleByLocalAxis(obstacleTransform, sideAxis);
            float searchScale = GetWorldScaleByLocalAxis(obstacleTransform, searchAxis);
            if (sideScale <= 0f || searchScale <= 0f)
            {
                positionOnNavMesh = Vector3.zero;
                return false;
            }

            float sideSize = GetAxis(_obstacleCollider.size, sideAxis);
            float searchHalfSize = GetAxis(_obstacleCollider.size, searchAxis) * 0.5f;
            if (sideScale * sideSize * 0.5f < MinObstacleColliderSize || searchScale * searchHalfSize < MinObstacleColliderSize)
            {
                positionOnNavMesh = Vector3.zero;
                return false;
            }

            float sideCenter = GetAxis(_obstacleCollider.center, sideAxis);
            float searchCenter = GetAxis(_obstacleCollider.center, searchAxis);
            float minSearch = searchCenter - searchHalfSize;
            float maxSearch = searchCenter + searchHalfSize;
            float stepWorld = Mathf.Max(_navMeshSearchStep, MinNavMeshSearchStep);
            float stepLocal = stepWorld / searchScale;
            float clampedStart = Mathf.Clamp(startSearchAxisPosition, minSearch, maxSearch);

            if (stepLocal > 0f)
            {
                int forwardSteps = Mathf.CeilToInt((maxSearch - clampedStart) / stepLocal);
                int backwardSteps = Mathf.CeilToInt((clampedStart - minSearch) / stepLocal);
                int maxSteps = Mathf.Max(forwardSteps, backwardSteps);
                float sideAxisPosition = sideCenter + sideSize * 0.5f * sideSign + (sideSign * outsideOffsetWorld) / sideScale;

                for (int i = 0; i <= maxSteps; i++)
                {
                    if (i <= forwardSteps)
                    {
                        float candidateSearch = Mathf.Min(clampedStart + stepLocal * i, maxSearch);
                        if (TrySamplePositionAlongCollider(characterModel, localSourcePosition, sideAxis, sideAxisPosition, searchAxis, candidateSearch, worldY, out positionOnNavMesh))
                        {
                            return true;
                        }
                    }

                    if (i > 0 && i <= backwardSteps)
                    {
                        float candidateSearch = Mathf.Max(clampedStart - stepLocal * i, minSearch);
                        if (TrySamplePositionAlongCollider(characterModel, localSourcePosition, sideAxis, sideAxisPosition, searchAxis, candidateSearch, worldY, out positionOnNavMesh))
                        {
                            return true;
                        }
                    }
                }
            }

            positionOnNavMesh = Vector3.zero;
            return false;
        }

        // PORTED_RVA: 0x53c8838
        private bool TrySamplePositionAlongCollider(
            CharacterModel characterModel,
            Vector3 localSourcePosition,
            int sideAxis,
            float sideAxisPosition,
            int searchAxis,
            float searchAxisPosition,
            float worldY,
            out Vector3 positionOnNavMesh)
        {
            float searchHalfSize = GetAxis(_obstacleCollider.size, searchAxis) * 0.5f;
            float searchCenter = GetAxis(_obstacleCollider.center, searchAxis);
            float clampedSearch = Mathf.Clamp(searchAxisPosition, searchCenter - searchHalfSize, searchCenter + searchHalfSize);

            Vector3 localCandidate = localSourcePosition;
            SetAxis(ref localCandidate, sideAxis, sideAxisPosition);
            SetAxis(ref localCandidate, searchAxis, clampedSearch);

            Vector3 worldCandidate = _obstacleCollider.transform.TransformPoint(localCandidate);
            return TrySamplePositionOnNavMesh(characterModel, worldCandidate, worldY, out positionOnNavMesh);
        }

        // PORTED_RVA: 0x53c82f8
        private float GetOutsideOffsetWorld(Vector3 localSourcePosition, int sideAxis, float sideSign)
        {
            float scale = GetWorldScaleByLocalAxis(_obstacleCollider.transform, sideAxis);
            float center = GetAxis(_obstacleCollider.center, sideAxis);
            float size = GetAxis(_obstacleCollider.size, sideAxis);
            float sourceAxisVal = GetAxis(localSourcePosition, sideAxis);
            float edge = center + size * 0.5f * sideSign;
            return Mathf.Max(0f, scale * Mathf.Abs(sourceAxisVal - edge));
        }

        // PORTED_RVA: 0x53c81c8
        private static float GetWorldScaleByLocalAxis(Transform targetTransform, int axis)
        {
            Vector3 localAxis = axis == XAxis ? Vector3.right : Vector3.forward;
            return targetTransform.TransformVector(localAxis).magnitude;
        }

        // PORTED_RVA: 0x53c82ec
        private static float GetAxis(Vector3 vector, int axis)
        {
            return axis == XAxis ? vector.x : vector.z;
        }

        // PORTED_RVA: 0x53c8948
        private static void SetAxis(ref Vector3 vector, int axis, float value)
        {
            if (axis == XAxis)
            {
                vector.x = value;
            }
            else
            {
                vector.z = value;
            }
        }

        // PORTED_RVA: 0x53c895c
        private void OnDisable()
        {
            _pushOutStates.Clear();
        }

        // PORTED_RVA: 0x53c89ac
        private void DrawNavMeshSearchDebugPoint(Vector3 position, bool success)
        {
            Vector3 center = position + Vector3.up * NavMeshSearchDebugPointSize;
            Vector3 dx = Vector3.right * NavMeshSearchDebugPointSize;
            Vector3 dz = Vector3.forward * NavMeshSearchDebugPointSize;
            Vector3 dy = Vector3.up * NavMeshSearchDebugPointSize;
            Color color = success ? Color.green : Color.red;
            Debug.DrawLine(center - dx, center + dx, color, NavMeshSearchDebugDuration);
            Debug.DrawLine(center - dz, center + dz, color, NavMeshSearchDebugDuration);
            Debug.DrawLine(center - dy, center + dy, color, NavMeshSearchDebugDuration);
        }

        // PORTED_RVA: 0x53c8c34
        private void OnValidate()
        {
            if (_navMeshSearchStep < MinNavMeshSearchStep)
            {
                _navMeshSearchStep = MinNavMeshSearchStep;
            }
        }

        // PORTED_RVA: 0x53c8c58
        public CharactersPushOutController()
        {
        }
    }
}
