// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseCharacterLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseCharacterLocationActionView : LocationActionView<UseCharacterLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x465cda4
        public UseCharacterLocationActionView(GameManager manager, BattleController battleController, UseCharacterLocationAction action)
            : base(manager, battleController, action)
        {
            _character = Action.TargetCharacter;
        }

        // PORTED_RVA: 0x465ce30
        protected override void OnActionComplete(ILocationAction action)
        {
            AvatarViewDescription avatarView = Manager.References.AvatarsView[_character.AvatarDescription.Id];
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "inventories", _character.Inventories },
                { "title_icon", avatarView.LootIcon },
                { "title_label", !avatarView.IsRandomName && !_character.IsPlayerCreated ? LocalizationManager.GetTermTranslation(_character.Name) : _character.Name },
                { "loot_source", "character" }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("loot", dialogParams));
            Manager.ModelView.DialogsModel.AddActionOnHiddenCurrentDialog(OnInventoryHide);
            Manager.SoundManager.PlaySound(avatarView.LootSound);
        }

        // PORTED_RVA: 0x465d188
        private void OnInventoryHide(string dialogId)
        {
            Manager.ModelView.DialogsModel.RemoveActionOnHiddenCurrentDialog(OnInventoryHide);
            if (_character != null && BattleController.Characters.ContainsKey(_character))
            {
                BattleController.Characters[_character].CallOnUseless();
            }
        }
    }
}
