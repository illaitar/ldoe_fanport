// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenarySlotContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Barracks;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.UI.Common.RawImageModel;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenarySlotContainer : MonoBehaviour
    {
        [SerializeField]
        private StateGroup _state;
        [SerializeField]
        private Button _button;
        [SerializeField]
        private Localize _label;
        [Space]
        [SerializeField]
        private Localize _mercenaryName;
        [SerializeField]
        private StateGroup _rarityState;
        [SerializeField]
        private Transform _characterPlacer;
        [SerializeField]
        private RawImageModelContainer _modelRenderer;
        [SerializeField]
        private MercenaryFractionController _fractionController;
        [Space]
        [SerializeField]
        private Image _loaderFractionIcon;
        [Space]
        [SerializeField]
        private ItemTooltipDrawer _objectDrawer;

        // PORTED_RVA: 0x51960cc
        public Button Button => _button;

        // PORTED_RVA: 0x51960d4
        public MercenaryFractionController FractionController => _fractionController;

        // PORTED_RVA: 0x51960dc
        public Transform CharacterPlacer => _characterPlacer;

        // PORTED_RVA: 0x51960e4
        public RawImageModelContainer ModelRenderer => _modelRenderer;

        // PORTED_RVA: 0x51960ec
        public void SetState(int state)
        {
            _state.State = state;
        }

        // PORTED_RVA: 0x5196108
        public void SetLabel(string label)
        {
            _label.SetTerm(label);
        }

        // PORTED_RVA: 0x5196120
        public void SetRarityState(int state)
        {
            _rarityState.State = state;
        }

        // PORTED_RVA: 0x519613c
        public void SetMercenaryName(string mercenaryName)
        {
            _mercenaryName.SetTerm(mercenaryName);
        }

        // PORTED_RVA: 0x5196154
        public void SetLoaderFraction(Sprite fractionIcon)
        {
            if (_loaderFractionIcon == null)
            {
                return;
            }

            _loaderFractionIcon.sprite = fractionIcon;
        }

        // PORTED_RVA: 0x51961ec
        public void InitObjectDrawer(GameManager manager, IItemTooltipDescription objectDescription)
        {
            if (_objectDrawer == null)
            {
                return;
            }

            _objectDrawer.Init(manager, objectDescription);
        }

        // PORTED_RVA: 0x5196288
        public void DisposeObjectDrawer()
        {
            if (_objectDrawer == null)
            {
                return;
            }

            _objectDrawer.Dispose();
        }

        // PORTED_RVA: 0x5196310
        public MercenarySlotContainer()
        {
        }
    }
}
