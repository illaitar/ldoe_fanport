// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseLocationCampfireLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Campfire;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.LocationCampfires;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseLocationCampfireLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly LocationCampfire _campfire;
        private readonly CharacterModel _character;

        public LocationCampfire Campfire
        {
            // PORTED_RVA: 0x45c5cb4
            get => _campfire;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45c5cbc
            get => _character;
        }

        // PORTED_RVA: 0x45c5cc4
        public UseLocationCampfireLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _campfire = (LocationCampfire)target;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x45c5e24
        protected override void OnInit()
        {
            Vector3 direction = _campfire.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position;
            _character.SetRotation(direction.normalized.RotationVector());
            IPrice startPrice = _campfire.Description.StartPrice;
            CampfireDialog dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<CampfireDialog>("campfire");
            if (dialog.IsShow)
            {
                return;
            }
            dialog.Show();
            dialog.SetPrice(_context.References, _character, startPrice);
            dialog.AddOnConfirm(OnCampfireOkClick);
            dialog.ConfirmButton.gameObject.SetActive(startPrice.Check(_context.Player, null, 1));
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45c6284
        private void OnCampfireOkClick(bool result)
        {
            if (result)
            {
                _campfire.Enable(_context.Player);
            }
        }

        // PORTED_RVA: 0x45c62b8
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45c6300
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45c6304
        protected override void Disposed()
        {
        }
    }
}
