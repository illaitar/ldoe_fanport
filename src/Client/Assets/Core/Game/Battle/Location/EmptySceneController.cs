// PORTED_CLASS: Assets.Core.Game.Battle.Location.EmptySceneController
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Scenes;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Views;
using Framework.Legacy.Core.Either;
using LdoeClient.Models.Friends;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public class EmptySceneController : ControllerBase, IMainSceneController, ISceneController
    {
        // PORTED_RVA: 0x4abaaac
        public event Action OnInited;

        // PORTED_RVA: 0x4ababe4
        public event Action<string> SideChatClosed;

        // PORTED_RVA: 0x4abad44
        public IUiController UiController { get; private set; }

        // PORTED_RVA: 0x4abad54
        public CharacterGenerationController CharacterGeneration { get; private set; }

        // PORTED_RVA: 0x4abad64
        public WeaponGenerationController WeaponGeneration { get; private set; }

        // PORTED_RVA: 0x4abadd8
        public CharacterModelView CharacterModelView { get; private set; }

        // PORTED_RVA: 0x4abadec
        public bool IsHome { get; private set; }

        // PORTED_RVA: 0x4abad74
        public void Init(GameManager manager)
        {
            OnInited?.Invoke();
        }

        // PORTED_RVA: 0x4abad90
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4abad94
        public void AddChild(string id, ISceneController controller)
        {
        }

        // PORTED_RVA: 0x4abad98
        public void OnSceneLoad(GameManager manager, string sceneName)
        {
        }

        // PORTED_RVA: 0x4abad9c
        public void OnSceneUnload()
        {
        }

        // PORTED_RVA: 0x4abada0
        public List<SkinnedMeshRenderer> GetEquipRenderers()
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x4abade8
        public void SetEnableFog(bool enable)
        {
        }

        // PORTED_RVA: 0x4abadfc
        public void OpenPrivateMessage(IFriendModel friendModel)
        {
        }

        // PORTED_RVA: 0x4abae00
        public void OpenPartyMessage()
        {
        }

        // PORTED_RVA: 0x4abae04
        public void CloseSideChat()
        {
        }

        // PORTED_RVA: 0x4abae08
        public bool CanBuild()
        {
            return false;
        }

        // PORTED_RVA: 0x4abae10
        public IEither<Unit, ISceneController> GetChildSceneController(string id)
        {
            return new Left<Unit, ISceneController>(Unit.unit);
        }

        // PORTED_RVA: 0x4abae8c
        public EmptySceneController()
        {
        }
    }
}
