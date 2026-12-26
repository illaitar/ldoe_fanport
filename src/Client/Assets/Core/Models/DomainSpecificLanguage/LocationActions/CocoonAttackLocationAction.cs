// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CocoonAttackLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CocoonAttackLocationAction : LocationActionBase<CocoonAttackLocationActionDescription>
    {
        private int _iteration;
        private double _counter;
        private readonly BattleContext _context;
        private List<Vector3>[] _pointsTo;

        public ILocationObject Target
        {
            // PORTED_RVA: 0x4540bd4
            get;
        }

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x4540bdc
            get;
        }

        // PORTED_RVA: 0x4540be4
        public CocoonAttackLocationAction(CocoonAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            Target = target;
            CharacterModel = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4540ccc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4540cd0
        protected override void OnStart()
        {
            _pointsTo = new List<Vector3>[Description.PointsTo.Length];
            for (int i = 0; i < Description.PointsTo.Length; i++)
            {
                _pointsTo[i] = new List<Vector3>(Description.PointsTo[i]);
            }
        }

        // PORTED_RVA: 0x4540e40
        public override void Update(double deltaTime)
        {
            if (_counter <= Description.SpawnInterval)
            {
                _counter += deltaTime;
                return;
            }

            for (int i = 0; i < Description.PointsFrom.Count; i++)
            {
                Spawn(i);
            }

            _counter = 0.0;
            _iteration++;
            if (_iteration >= 2)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4540f30
        private void Spawn(int index)
        {
            SpawnCocoonBabyLocationActionDescription description = _context.References.LocationActions.Get<SpawnCocoonBabyLocationActionDescription>("cocoon_baby_spawn");
            List<Vector3> points = _pointsTo[index];
            int randomIndex = Random.Range(0, points.Count);
            Vector3 to = points[randomIndex];
            points.RemoveAt(randomIndex);
            SpawnCocoonBabyLocationAction action = new SpawnCocoonBabyLocationAction(description, _context, CharacterModel, CharacterModel.CurrentTarget.Item);
            action.SetPath(Description.PointsFrom[index], to);
            _context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x4541134
        protected override void Disposed()
        {
        }
    }
}
