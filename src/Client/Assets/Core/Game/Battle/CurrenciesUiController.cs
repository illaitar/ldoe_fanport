// PORTED_CLASS: Assets.Core.Game.Battle.CurrenciesUiController
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public sealed class CurrenciesUiController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly CurrenciesUiContainer _container;
        private readonly CurrenciesPanelDescription _description;
        private readonly IDictionary<string, int> _resourcesContainersMap;

        // PORTED_RVA: 0x4a33cec
        public CurrenciesUiController(GameManager manager, CurrenciesUiContainer containerCurrenciesUiContainer)
        {
            _manager = manager;
            _container = containerCurrenciesUiContainer;
            _description = new CurrenciesPanelDescription(_manager.References.ContentViews["season_currencies_panel"].ParamsNode);
            _resourcesContainersMap = new Dictionary<string, int>(_container.Items.Count);
        }

        // PORTED_RVA: 0x4a33ec0
        protected override void OnActivate()
        {
            UpdateView();
            _manager.ModelView.SecondsRate.OnTick += SecondsRateOnOnTick;
            foreach (CurrenciesUiPanelItemDescription item in _description.ResourcesToShow)
            {
                if (item.ResourceId == null)
                {
                    _manager.Player.Context.SyncModels.UserModel.Resources[item.SyncResourceId].AmountChanged += OnSyncResourceChanged;
                }
                else
                {
                    item.ResourceId.GetResource(_manager.Player, out _).AmountChanged += OnResourceChanged;
                }
            }
        }

        // PORTED_RVA: 0x4a345f4
        private void UpdateView()
        {
            int containerIndex = 0;
            foreach (CurrenciesUiPanelItemDescription item in _description.ResourcesToShow)
            {
                (string id, double amount) = item.GetResourceAmount(_manager.Player);
                if (item.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    _resourcesContainersMap[id] = containerIndex;
                    DrawResource(amount, item.GetResourceIcon(_manager.Player), containerIndex);
                    containerIndex++;
                }
                else
                {
                    _resourcesContainersMap.Remove(id);
                }
            }

            for (int i = containerIndex; i < _container.Items.Count; i++)
            {
                _container.Items[i].Root.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4a356d4
        private void SecondsRateOnOnTick()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4a356d8
        private void OnResourceChanged(IResource resource, double oldValue, double newValue)
        {
            if (_resourcesContainersMap.TryGetValue(resource.Id, out int containerIndex))
            {
                DrawResource(resource.GetAmount(), _manager.References.ResourceViewDescriptions[resource.Id].Icon, containerIndex);
            }
        }

        // PORTED_RVA: 0x4a35938
        private void OnSyncResourceChanged(Framework.Legacy.Ecs.Resource.IResource resource, long oldAmount, long newAmount)
        {
            if (_resourcesContainersMap.TryGetValue(resource.Id, out int containerIndex))
            {
                DrawResource(resource.Amount, _manager.References.ServerResourceViewDescriptions[resource.Id].Icon, containerIndex);
            }
        }

        // PORTED_RVA: 0x4a3548c
        private void DrawResource(double resourceAmount, string resourceIcon, int containerIndex)
        {
            if (containerIndex < _container.Items.Count)
            {
                _container.Items[containerIndex].Root.SetSafeActive(true);
                _container.Items[containerIndex].InitialDraw(resourceAmount.ToString(CultureInfo.CurrentCulture), _manager.LoadManager.GetSprite(resourceIcon));
            }
        }

        // PORTED_RVA: 0x4a35bdc
        protected override void OnDeactivate()
        {
            _manager.ModelView.SecondsRate.OnTick -= SecondsRateOnOnTick;
            foreach (CurrenciesUiPanelItemDescription item in _description.ResourcesToShow)
            {
                if (item.ResourceId == null)
                {
                    _manager.Player.Context.SyncModels.UserModel.Resources[item.SyncResourceId].AmountChanged -= OnSyncResourceChanged;
                }
                else
                {
                    item.ResourceId.GetResource(_manager.Player, out _).AmountChanged -= OnResourceChanged;
                }
            }

            if (_container != null)
            {
                foreach (CurrencyUiItem item in _container.Items)
                {
                    item.Root.SetSafeActive(false);
                }
            }
        }
    }
}
