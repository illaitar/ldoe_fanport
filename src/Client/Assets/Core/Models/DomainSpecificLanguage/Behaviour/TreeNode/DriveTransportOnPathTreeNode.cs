// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DriveTransportOnPathTreeNode
using System;
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DriveTransportOnPathTreeNode : BehaviourTreeNode<DriveTransportOnPathTreeNodeDescription>
    {
        private interface ITransportControlMode
        {
            bool Check(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance);
            float CalculateAcceleration(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance);
            float CalculateTurn(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance);
        }

        private class RegularTransportControlMode : ITransportControlMode
        {
            // PORTED_RVA: 0x4686554
            public RegularTransportControlMode()
            {
            }

            // PORTED_RVA: 0x468655c
            public bool Check(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance)
            {
                _ = behaviourOwner.Position;
                _ = Quaternion.Euler(behaviourOwner.Rotation) * Vector3.forward;
                return true;
            }

            // PORTED_RVA: 0x4686644
            public float CalculateAcceleration(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance)
            {
                Vector3 forward = behaviourOwner.Transport.Rotation * Vector3.forward;
                Vector3 desiredDir = ((nextPathPointToTarget - behaviourOwner.Position) + behaviourOwner.Transport.Rotation * Vector3.back * 1.3f).normalized;
                Vector3 origin = behaviourOwner.Position + Vector3.up * 0.5f + forward * 0.5f;
                Vector3 dir = (forward * 1.7f).normalized;
                int mask = LayerMask.NameToLayer("Obstacle") | LayerMask.NameToLayer("Character");
                bool hit = Physics.Raycast(origin, dir, 0.5f, mask);
                float dot = Vector3.Dot(forward, desiredDir);
                float minAccelFactor = Mathf.Min(1f, description.MinAcceleration);
                float angleTerm = (float)Math.Pow(dot, description.AngleFactorAcceleration);
                float distFactor = Mathf.Exp(-(distance * description.DistanceFactorAcceleration));
                float hitAccel = Mathf.Max(0f, Mathf.Min(hit ? -0.6f : 0.6f, distance / 6f - 2f));
                float raw = hitAccel + description.MinAcceleration + (1f - minAccelFactor) * distFactor * angleTerm;
                return Mathf.Clamp(raw, -1f, 1f);
            }

            // PORTED_RVA: 0x4686c90
            public float CalculateTurn(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance)
            {
                Vector3 forward = behaviourOwner.Transport.Rotation * Vector3.forward;
                Vector3 origin = behaviourOwner.Position + Vector3.up + forward * 0.5f;
                Vector3 dir = (forward * 1.7f).normalized;
                int mask = LayerMask.NameToLayer("Obstacle") | LayerMask.NameToLayer("Character");
                bool hit = Physics.Raycast(origin, dir, 0.5f, mask);
                Vector3 right = behaviourOwner.Transport.Rotation * Vector3.right;
                Vector3 backOffset = behaviourOwner.Transport.Rotation * Vector3.back;
                Vector3 targetDir = ((nextPathPointToTarget - behaviourOwner.Position) + backOffset * 1.3f).normalized;
                float dot = Vector3.Dot(right, targetDir);
                float sign = dot < 0f ? -1f : 1f;
                float turn = (float)Math.Pow(Mathf.Abs(dot), 0.7f);
                return (hit ? -sign : sign) * turn;
            }
        }

        private class BackOffControlMode : ITransportControlMode
        {
            // PORTED_RVA: 0x468654c
            public BackOffControlMode()
            {
            }

            // PORTED_RVA: 0x46872b0
            public bool Check(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance)
            {
                Vector3 toTarget = nextPathPointToTarget - behaviourOwner.Position;
                Vector3 forward = Quaternion.Euler(behaviourOwner.Rotation) * Vector3.forward;
                float angle = Vector3.Angle(toTarget, forward);
                float distNorm = DistanceNormalize(distance);
                float areaNorm = AreaAroundNormalize(behaviourOwner);
                return NormalizationFunction(distNorm, angle, areaNorm);
            }

            // PORTED_RVA: 0x468752c
            private float DistanceNormalize(float distance)
            {
                return distance * 0.04f * distance * (float)Math.Exp(-(distance * 0.04f * distance)) * 2.7182817f + (float)Math.Pow(distance, 3.0) * -0.0001f;
            }

            // PORTED_RVA: 0x46875e0
            private float AreaAroundNormalize(CharacterModel behaviourOwner)
            {
                Vector3 pos = behaviourOwner.Position;
                Quaternion rot = Quaternion.Euler(behaviourOwner.Rotation);
                List<Vector3> dirs = new List<Vector3>
                {
                    new Vector3(1f, 0f, 1f),
                    new Vector3(1f, 0f, -1f),
                    new Vector3(-1f, 0f, 1f),
                    new Vector3(-1f, 0f, -1f)
                };
                float sum = 0f;
                foreach (Vector3 dir in dirs)
                {
                    Vector3 worldDir = rot * dir;
                    int mask = LayerMask.GetMask("Obstacle");
                    float dist = 10f;
                    if (Physics.Raycast(pos + Vector3.up * 0.3f, worldDir, out RaycastHit hit, 10f, mask))
                    {
                        dist = hit.distance;
                    }
                    sum += dist;
                }
                return sum / (dirs.Count * 10f);
            }

            // PORTED_RVA: 0x4687b48
            private bool NormalizationFunction(double distanceNormalized, float angle, float area)
            {
                return 1.0 <= distanceNormalized * (double)0.01f * (double)(area * -0.7f + 1f) + (double)(angle * 0.01f * (area * -0.3f + 1f));
            }

            // PORTED_RVA: 0x4687ba8
            public float CalculateAcceleration(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance)
            {
                return -1f;
            }

            // PORTED_RVA: 0x4687bb0
            public float CalculateTurn(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance)
            {
                Vector3 dir = nextPathPointToTarget - behaviourOwner.Position;
                Vector3 right = Quaternion.Euler(behaviourOwner.Rotation) * Vector3.right;
                float dot = Vector3.Dot(dir, right);
                if (dot == 0f)
                {
                    dot = 1e-05f;
                }
                return -dot / dot;
            }
        }

        private Vector3 _currentControls;
        private int _nextMoveTarget;
        private float _distance;
        private Vector3 _targetPoint;
        private int _navPoint;
        private Vector3 _nextPathPointToTarget;
        private Vector3[] _navMeshPathToNextPoint;
        private List<ITransportControlMode> _controlModes;
        private ITransportControlMode _controlMode;

        // PORTED_RVA: 0x468638c
        public DriveTransportOnPathTreeNode()
        {
            _controlModes = new List<ITransportControlMode>
            {
                new BackOffControlMode(),
                new RegularTransportControlMode()
            };
        }

        // PORTED_RVA: 0x468583c
        protected override void OnInit()
        {
            if (!HasTargetPointStorage())
            {
                _nextMoveTarget = 0;
            }
            _navPoint = 0;
            _currentControls = Vector3.zero;
        }

        // PORTED_RVA: 0x4685890
        private void SetNextControlMode(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 nextPathPointToTarget, DriveTransportOnPathTreeNodeDescription description, float distance)
        {
            foreach (ITransportControlMode mode in _controlModes)
            {
                if (mode.Check(player, location, behaviourOwner, nextPathPointToTarget, description, distance))
                {
                    _controlMode = mode;
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4685864
        private bool HasTargetPointStorage()
        {
            return !string.IsNullOrEmpty(_description.CurrentDriveTargetIndexVariableName);
        }

        // PORTED_RVA: 0x4685aa0
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (!OnBike(behaviourOwner))
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            if (HasTargetPointStorage())
            {
                SetNextMoveTargetFromVariable(behaviourOwner);
            }

            SetTargetPoint(player, location, behaviourOwner);
            SetNextControlMode(player, location, behaviourOwner, _nextPathPointToTarget, _description, _distance);
            UpdateControls(context.ManagerModelView.DpadModelView, player, location, behaviourOwner);
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x4685c9c
        private void SetNextMoveTargetFromVariable(CharacterModel behaviourOwner)
        {
            double value = behaviourOwner.GetVar(_description.CurrentDriveTargetIndexVariableName);
            _nextMoveTarget = value != double.PositiveInfinity ? (int)value : int.MinValue;
        }

        // PORTED_RVA: 0x4685b60
        private static bool OnBike(CharacterModel behaviourOwner)
        {
            return behaviourOwner.States["drive"].Activated;
        }

        // PORTED_RVA: 0x4685cec
        private void SetTargetPoint(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            NavMeshPath path = new NavMeshPath();
            _targetPoint = _description.PathPoints[_nextMoveTarget].Generate(player, location, behaviourOwner, null);
            NavMesh.CalculatePath(behaviourOwner.Position, _targetPoint, behaviourOwner.AvatarDescription.AreaMask, path);
            _navMeshPathToNextPoint = path.corners;
            _navPoint = 0;
        }

        // PORTED_RVA: 0x4685e78
        private void UpdateControls(DpadModelView dpad, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            UpdateNextMovePoint(player, location, behaviourOwner);
            _currentControls.x = _controlMode.CalculateTurn(player, location, behaviourOwner, _nextPathPointToTarget, _description, _distance);
            _currentControls.z = _controlMode.CalculateAcceleration(player, location, behaviourOwner, _nextPathPointToTarget, _description, _distance);
            dpad.SetDpadDirection(Quaternion.Euler(0f, 45f, 0f) * _currentControls);
        }

        // PORTED_RVA: 0x468608c
        private void UpdateNextMovePoint(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            int step = 1;
            while (true)
            {
                _nextPathPointToTarget = _navMeshPathToNextPoint.Length != 0
                    ? _navMeshPathToNextPoint[_navPoint]
                    : _targetPoint;
                _distance = Vector3.Distance(behaviourOwner.Position, _nextPathPointToTarget);
                if (_description.ReachPointDistance <= _distance)
                {
                    break;
                }

                _navPoint++;
                if (_navPoint >= _navMeshPathToNextPoint.Length || step >= _navMeshPathToNextPoint.Length)
                {
                    break;
                }

                step++;
            }

            if (Vector3.Distance(behaviourOwner.Position, _targetPoint) >= _description.ReachPointDistance)
            {
                return;
            }

            _nextMoveTarget++;
            if (_nextMoveTarget >= _description.PathPoints.Count)
            {
                _nextMoveTarget = _description.MoveOnCycle ? 0 : _description.PathPoints.Count - 1;
            }

            if (HasTargetPointStorage())
            {
                StoreNextMovePoint(behaviourOwner);
            }

            NavMeshPath path = new NavMeshPath();
            _targetPoint = _description.PathPoints[_nextMoveTarget].Generate(player, location, behaviourOwner, null);
            NavMesh.CalculatePath(behaviourOwner.Position, _targetPoint, behaviourOwner.AvatarDescription.AreaMask, path);
            _navMeshPathToNextPoint = path.corners;
            _navPoint = 0;
        }

        // PORTED_RVA: 0x4686358
        private void StoreNextMovePoint(CharacterModel behaviourOwner)
        {
            behaviourOwner.SetVar(_description.CurrentDriveTargetIndexVariableName, _nextMoveTarget >= 0 ? _nextMoveTarget : 0.0);
        }
    }
}
