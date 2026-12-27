// PORTED_CLASS: Client.Game.Dialogs.Market.CurrencyResourceView
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.Description.ResourceProviders;
using Assets.Core.Models.Users;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Game.Dialogs.Market
{
    public class CurrencyResourceView : MonoBehaviour
    {
        [SerializeField]
        private CustomText _amount;
        [SerializeField]
        private Image _icon;
        private Player _player;
        private IResourceProviderDescription _resourceProvider;
        private IResource _resource;
        private global::Framework.Legacy.Ecs.Resource.IResource _syncResource;

        // PORTED_RVA: 0x51254c0
        public double Amount => _syncResource != null ? _syncResource.Amount : _resource.GetAmount();

        // PORTED_RVA: 0x512563c
        public void Init(GameManager manager, IResourceProviderDescription resourceProvider)
        {
            _player = manager.Player;
            _syncResource = null;
            _resourceProvider = resourceProvider;
            _resource = resourceProvider.GetResource(manager.Player, out ResourceViewDescription resourceView);
            _icon.sprite = manager.LoadManager.GetSprite(resourceView.IconSmall);
            Attach();
        }

        // PORTED_RVA: 0x5125948
        public void InitSync(GameManager manager, string syncResourceId)
        {
            _player = manager.Player;
            _resourceProvider = null;
            _resource = null;
            _syncResource = manager.Player.Context.SyncModels.UserModel.Resources[syncResourceId];
            _icon.sprite = manager.LoadManager.GetSprite(manager.References.ServerResourceViewDescriptions[syncResourceId].IconSmall);
            _syncResource.AmountChanged += OnSyncResourceChanged;
        }

        // PORTED_RVA: 0x5125c84
        public void Update()
        {
            Draw(Amount);
        }

        // PORTED_RVA: 0x5125d48
        public void Dispose()
        {
            if (_syncResource != null)
            {
                _syncResource.AmountChanged -= OnSyncResourceChanged;
                return;
            }

            Detach();
        }

        // PORTED_RVA: 0x5125c9c
        private void Draw(double value)
        {
            _amount.text = string.Format("{0}", (int)value);
        }

        // PORTED_RVA: 0x5126004
        private void Rebind()
        {
            Detach();
            _resource = _resourceProvider.GetResource(_player, out _);
            Attach();
        }

        // PORTED_RVA: 0x5125798
        private void Attach()
        {
            _resource.AmountChanged += OnResourceChanged;
            _resourceProvider.AttachOnChangeResource(_player, OnResourceChanged);
        }

        // PORTED_RVA: 0x5125e4c
        private void Detach()
        {
            _resource.AmountChanged -= OnResourceChanged;
            _resourceProvider.DetachOnChangeResource(_player, OnResourceChanged);
        }

        // PORTED_RVA: 0x51260e0
        private void OnResourceChanged(IResource resource, double oldValue, double newValue)
        {
            Draw(newValue);
        }

        // PORTED_RVA: 0x51260e8
        private void OnSyncResourceChanged(global::Framework.Legacy.Ecs.Resource.IResource resource, long oldAmount, long newAmount)
        {
            Draw(newAmount);
        }

        // PORTED_RVA: 0x51260f0
        private void OnResourceChanged()
        {
            Rebind();
            Draw(Amount);
        }

        // PORTED_RVA: 0x5126110
        public CurrencyResourceView()
        {
        }
    }
}
