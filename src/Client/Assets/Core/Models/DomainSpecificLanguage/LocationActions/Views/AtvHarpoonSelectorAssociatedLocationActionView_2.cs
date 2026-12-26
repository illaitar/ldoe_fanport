// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.AtvHarpoonSelectorAssociatedLocationActionView`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    internal abstract class AtvHarpoonSelectorAssociatedLocationActionView<TLocationAction, TDescription> : LocationActionView<TLocationAction, TDescription>
        where TLocationAction : class, ITransportLocationAction
        where TDescription : AtvHarpoonSelectorAssociatedLocationActionViewDescription
    {
        protected readonly GeneralTransportController _transportController;
        protected readonly DynamicTransportContainer _atvContainer;
        private AtvHarpoonContainer _root;

        // PORTED_RVA: 0x7b25d4c
        public AtvHarpoonSelectorAssociatedLocationActionView(GameManager manager, BattleController battleController, TLocationAction action)
            : base(manager, battleController, action)
        {
            _transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[Action.TransportModel];
            _atvContainer = _transportController.DynamicTransportContainer;
        }

        // PORTED_RVA: 0x7b25ea4
        protected bool CheckStack()
        {
            IInventoryCell[] cells = Action.TransportModel.ModuleBox.Cells;
            string stackId = ViewDescription.StackId;
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i].Stack != null && cells[i].Stack.Id == stackId)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x7b25f68
        protected bool TryGetRoot(out AtvHarpoonContainer root)
        {
            root = null;
            if (_root != null)
            {
                root = _root;
                return true;
            }
            if (_atvContainer.TryGetGameObject(ViewDescription.PrefabName, out GameObject gameObject) && gameObject.TryGetComponent(out root))
            {
                _root = root;
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x7b26074
        protected bool TryResolveSelector(out HarpoonTargetSelector selector)
        {
            selector = null;
            if (!TryGetRoot(out AtvHarpoonContainer root))
            {
                return false;
            }
            selector = root.GetComponentInChildren<HarpoonTargetSelector>(true);
            if (selector == null)
            {
                return false;
            }
            selector.gameObject.SetActive(true);
            return true;
        }
    }
}
