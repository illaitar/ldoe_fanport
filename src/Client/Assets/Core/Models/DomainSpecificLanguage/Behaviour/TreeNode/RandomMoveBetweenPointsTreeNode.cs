// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RandomMoveBetweenPointsTreeNode
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RandomMoveBetweenPointsTreeNode : MultiplePointsMovementNodeBase<RandomMoveBetweenPointsDescription>
    {
        private readonly Queue<int> _previousPoints;

        // PORTED_RVA: 0x469c378
        protected override int GetFirstPointIndex(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return Random.Range(0, _pointsCount);
        }

        // PORTED_RVA: 0x469c38c
        protected override bool CheckContinueTreeNodeRunning()
        {
            if (_previousPoints.Count >= _pointsCount)
            {
                return false;
            }

            if (_previousPoints.Count + 1 < _pointsCount)
            {
                return true;
            }

            return _previousPoints.Count == _description.DontRepeatPreviousPointsCount;
        }

        // PORTED_RVA: 0x469c410
        protected override int FindNextPointIndex()
        {
            _previousPoints.Enqueue(_currentPointIndex);
            if (_previousPoints.Count > _description.DontRepeatPreviousPointsCount)
            {
                _previousPoints.Dequeue();
            }

            List<int> list = new List<int>(_pointsCount);
            for (int i = 0; i < _pointsCount; i++)
            {
                if (!_previousPoints.Contains(i))
                {
                    list.Add(i);
                }
            }

            return list[Random.Range(0, list.Count)];
        }

        // PORTED_RVA: 0x469c5f4
        public RandomMoveBetweenPointsTreeNode()
        {
            _previousPoints = new Queue<int>();
        }
    }
}
