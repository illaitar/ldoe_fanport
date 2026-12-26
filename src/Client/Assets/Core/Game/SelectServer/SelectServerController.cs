// PORTED_CLASS: Assets.Core.Game.SelectServer.SelectServerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Scenes;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Views;
using LdoeClient.Models.Friends;
using UnityEngine;

namespace Assets.Core.Game.SelectServer
{
    public class SelectServerController : SceneControllerBase, IMainSceneController, ISceneController
    {
        public event Action<string> SideChatClosed;

        // PORTED_RVA: 0x48278d4
        // PORTED_RVA: 0x48278dc
        public IUiController UiController { get; private set; }

        // PORTED_RVA: 0x48278e4
        // PORTED_RVA: 0x48278ec
        public CharacterGenerationController CharacterGeneration { get; private set; }

        // PORTED_RVA: 0x48278f4
        // PORTED_RVA: 0x48278fc
        public WeaponGenerationController WeaponGeneration { get; private set; }

        // PORTED_RVA: 0x4827948
        // PORTED_RVA: 0x4827950
        public CharacterModelView CharacterModelView { get; private set; }

        // PORTED_RVA: 0x482795c
        public bool IsHome => false;

        // PORTED_RVA: 0x4827904
        protected override void OnInit(GameManager manager)
        {
            CallInitCompleted();
        }

        // PORTED_RVA: 0x482793c
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4827940
        public List<SkinnedMeshRenderer> GetEquipRenderers()
        {
            return null;
        }

        // PORTED_RVA: 0x4827958
        public void SetEnableFog(bool enable)
        {
        }

        // PORTED_RVA: 0x4827964
        public void OpenPrivateMessage(IFriendModel friendModel)
        {
        }

        // PORTED_RVA: 0x4827968
        public void OpenPartyMessage()
        {
        }

        // PORTED_RVA: 0x482796c
        public void CloseSideChat()
        {
        }

        // PORTED_RVA: 0x4827970
        public bool CanBuild()
        {
            return false;
        }

        // PORTED_RVA: 0x4827978
        public SelectServerController()
        {
        }
    }
}
