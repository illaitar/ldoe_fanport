// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.BaitComponentController
using System.Collections.Generic;
using Assets.Core.Ecs.System;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class BaitComponentController : LocationSbyteDataItemComponentController
    {
        private readonly BaitSystem _baitSystem;

        // PORTED_RVA: 0x4b059c4
        public BaitComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, BaitObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _baitSystem = _context.Engine.GetSystem<BaitSystem>("bait");
        }

        // PORTED_RVA: 0x4b05aec
        protected override void OnInit()
        {
            base.OnInit();
            if (_resource.GetValue() <= 0)
            {
                _context.Engine.GetSystem<ObjectsRemoveSystem>("objects_remove").Add(_locationObject);
            }
            else if (AddAvatarsProperty(_context, _locationObject))
            {
                _baitSystem.Add(_locationObject);
            }
            else
            {
                _resource.SetValue(0);
            }
        }

        // PORTED_RVA: 0x4b05c70
        private bool AddAvatarsProperty(BattleContext context, LocationObjectModel objectModel)
        {
            BaitObject baitObject = new BaitObject();
            BaitObjectComponentDescription description = (BaitObjectComponentDescription)ComponentDescription;
            int totalCount = 0;
            foreach (KeyValuePair<string, object> pair in description.Avatars)
            {
                IDictionary<string, object> node = (IDictionary<string, object>)pair.Value;
                string requirementId = node.GetString("requirement_id", string.Empty);
                if (context.References.Requirements[requirementId].Requirement.Check(context.Player, context.StandardArguments))
                {
                    string behaviour = node.GetString("behaviour", string.Empty);
                    int count = node.GetInt("count", 0);
                    totalCount += count;
                    baitObject.BaitAvatars.Add((new BaitAvatar { AvatarId = pair.Key, Behaviour = behaviour }, count));
                }
            }
            if (totalCount != 0)
            {
                int rate = description.Amount / totalCount;
                baitObject.Rate = rate;
                baitObject.Amount = (sbyte)(totalCount * rate);
                objectModel.SetProperty("bait_avatars", new NonSerializableProperty<BaitObject>(baitObject));
            }
            return totalCount != 0;
        }

        // PORTED_RVA: 0x4b06408
        protected override void OnDispose()
        {
            if (_resource != null && _resource.GetValue() > 0)
            {
                _baitSystem.Remove(_locationObject);
            }
            base.OnDispose();
        }
    }
}
