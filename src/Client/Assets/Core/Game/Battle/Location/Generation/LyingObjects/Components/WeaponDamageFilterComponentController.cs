// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.WeaponDamageFilterComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class WeaponDamageFilterComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.WeaponDamageFilterObjectComponentDescription>
    {
        private readonly global::Assets.Core.Models.Characters.CharacterModel _character;

        // PORTED_RVA: 0x4b20168
        public WeaponDamageFilterComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.WeaponDamageFilterObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _character = (global::Assets.Core.Models.Characters.CharacterModel)locationObject;
        }

        // PORTED_RVA: 0x4b20230
        protected override void OnInit()
        {
            foreach (string weaponId in ComponentDescription.WeaponIds)
            {
                _character.WeaponDamageFilter.Add(weaponId);
            }
        }

        // PORTED_RVA: 0x4b20398
        protected override void OnDispose()
        {
            foreach (string weaponId in ComponentDescription.WeaponIds)
            {
                _character.WeaponDamageFilter.Remove(weaponId);
            }
        }
    }
}
