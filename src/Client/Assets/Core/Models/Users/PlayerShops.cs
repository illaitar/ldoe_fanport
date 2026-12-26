// PORTED_CLASS: Assets.Core.Models.Users.PlayerShops
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Models.Description;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Client.Models.Common;
using Extensions;

namespace Assets.Core.Models.Users
{
    public class PlayerShops : BaseCoreController, IModel, ISerializableObject, IUpdated
    {
        private readonly Dictionary<string, IPlayerShop> _shops = new Dictionary<string, IPlayerShop>();

        // PORTED_RVA: 0x5fa066c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f99288
        public PlayerShops(Player player, Descriptions<IPlayerShopDescription> shopDescriptions, IDictionary<string, object> initNode)
        {
            foreach ((string key, IPlayerShopDescription description) in shopDescriptions)
            {
                _shops.Add(key, FactoryManager.Factory.Build<IPlayerShop>(description.Type, player, description, initNode.TryGetNode(key)));
            }
        }

        // PORTED_RVA: 0x5fa0674
        protected override void OnActivate()
        {
            foreach (IPlayerShop shop in _shops.Values)
            {
                shop.Activate();
            }
        }

        // PORTED_RVA: 0x5fa0834
        protected override void OnDeactivate()
        {
            foreach (IPlayerShop shop in _shops.Values)
            {
                shop.Deactivate();
            }
        }

        // PORTED_RVA: 0x5fa09f0
        public IPlayerShop GetShop(string key)
        {
            return _shops[key];
        }

        // PORTED_RVA: 0x5fa0a48
        public void Update(double deltaTime)
        {
            foreach (IPlayerShop shop in _shops.Values)
            {
                if (shop is IUpdated updated)
                {
                    updated.Update(deltaTime);
                }
            }
        }

        // PORTED_RVA: 0x5fa0c1c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needComma = false;
            foreach ((string key, IPlayerShop shop) in _shops)
            {
                if (shop.IsSerializable)
                {
                    if (needComma)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKeyValue(key, (ISerializableObject)shop);
                    needComma = true;
                }
            }
            writer.WriteDictionaryEnd();
        }
    }
}
