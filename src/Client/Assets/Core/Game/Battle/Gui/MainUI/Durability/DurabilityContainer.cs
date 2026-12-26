// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Durability.DurabilityContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Durability
{
    public class DurabilityContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject RootGo;
        [SpaceAttribute]
        public Image Head;
        public Image Body;
        public Image Legs;
        public Image Boots;
        public Image Weapon;
        [SpaceAttribute]
        public Sprite SteelarmWeaponNormal;
        public Sprite SteelarmWeaponBroken;
        [SpaceAttribute]
        public Sprite FirearmWeaponNormal;
        public Sprite FirearmWeaponBroken;
        [SpaceAttribute]
        public Sprite HeadNormal;
        public Sprite HeadBroken;
        [SpaceAttribute]
        public Sprite BodyNormal;
        public Sprite BodyBroken;
        [SpaceAttribute]
        public Sprite LegsNormal;
        public Sprite LegsBroken;
        [SpaceAttribute]
        public Sprite BootsNormal;
        public Sprite BootsBroken;
        [HeaderAttribute("ATV")]
        [SerializeField]
        private StateElementBase _atvActiveStateGroup;
        [SerializeField]
        private StateGroup _atvArmorStateGroup;
        [SerializeField]
        private StateGroup _atvWheelsStateGroup;
        [SerializeField]
        private StateGroup _atvRamStateGroup;

        // PORTED_RVA: 0x4ce2fa4
        public void SetAtvArmorState(int state)
        {
            _atvArmorStateGroup.State = state;
            ActivateAtvGroupIfNeed();
        }

        // PORTED_RVA: 0x4ce30fc
        public void SetAtvWheelsState(int state)
        {
            _atvWheelsStateGroup.State = state;
            ActivateAtvGroupIfNeed();
        }

        // PORTED_RVA: 0x4ce3128
        public void SetAtvRamState(int state)
        {
            _atvRamStateGroup.State = state;
            ActivateAtvGroupIfNeed();
        }

        // PORTED_RVA: 0x4ce2598
        public void HideAtvGroup()
        {
            _atvActiveStateGroup.State = 0;
        }

        // PORTED_RVA: 0x4ce33cc
        private void ActivateAtvGroupIfNeed()
        {
            bool needActive = _atvArmorStateGroup.State > 0 || _atvWheelsStateGroup.State > 0 || _atvRamStateGroup.State > 0;
            _atvActiveStateGroup.State = needActive ? 1 : 0;
        }

        // PORTED_RVA: 0x4ce344c
        public DurabilityContainer()
        {
        }
    }
}
