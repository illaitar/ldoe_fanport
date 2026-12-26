// PORTED_CLASS: Assets.Core.Manager.ModelViews.NewSkinAnalyticsSender
using System.Collections.Generic;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.Sync.Skins;
using Assets.Core.Models.Transport;
using Extensions;
using LdoeClient.Models.Skins;

namespace Assets.Core.Manager.ModelViews
{
    public static class NewSkinAnalyticsSender
    {
        // PORTED_RVA: 0x5841628
        public static void SendNewSyncSkinData(Dictionary<ISkinModel, string> syncSkinsToGroup, ISkinsModel skinsModel, ISkinModel skinModel, EntityContext context, SyncCharacterSkinViewDescription viewDescription)
        {
            if (!syncSkinsToGroup.TryGetValue(skinModel, out string groupId))
            {
                return;
            }

            string bikeGroupId = skinsModel.GetBikeSkinGroupModel().Description.Id;
            string backpackGroupId = skinsModel.GetBackpackSkinGroupModel().Description.Id;
            string underwearGroupId = skinsModel.GetUnderwearSkinGroupModel().Description.Id;

            if (groupId == bikeGroupId)
            {
                SendNewSyncBikePattern(context, viewDescription);
            }
            else if (groupId == backpackGroupId || groupId == underwearGroupId)
            {
                SendNewSyncCharacterSkin(context, viewDescription);
            }
        }

        // PORTED_RVA: 0x5841bb0
        private static void SendNewSyncCharacterSkin(EntityContext context, SyncCharacterSkinViewDescription viewDescription)
        {
            if (context.Player.Character.Skins.TryGetSkin(viewDescription.SkinId, out CharacterSkin skin))
            {
                SendNewSkinData(context, skin);
            }
            else
            {
                context.AnalyticsManager.CustomTrack(true, true, "skins", "", "", 1, "");
            }
        }

        // PORTED_RVA: 0x5841abc
        private static void SendNewSyncBikePattern(EntityContext context, SyncCharacterSkinViewDescription viewDescription)
        {
            if (context.Player.Transport.TransportPatterns.TryGetPattern(viewDescription.SkinId, out TransportPattern pattern))
            {
                SendNewTransportSkinData(context, pattern);
            }
            else
            {
                context.AnalyticsManager.CustomTrack(true, true, "chopper", "skin", "", 1, "");
            }
        }

        // PORTED_RVA: 0x5841ed0
        public static void SendNewTransportSkinData(EntityContext context, TransportPattern skin)
        {
            TransportModel transport = context.Player.Transport.Get<TransportModel>(skin.TransportId);
            string locationId = context.BattleContext.LocationsManager.GetCurrentLocationId();
            string skinId = skin.Description.Id;
            string rarity = skin.ViewDescription.RareNumber.ToString();
            int level = transport.TransportLevelIndex + 1;

            if (transport.TransportType == "atv")
            {
                context.AnalyticsManager.SendAtvTrack("skin", skinId, 1, locationId, level);
                SendNewSkinOpened(context, "atv", skinId, rarity);
            }
            else
            {
                Dictionary<string, object> extra = new Dictionary<string, object>
                {
                    { "value_2", level.ToString() }
                };
                context.AnalyticsManager.CustomTrack(true, true, "chopper", "skin", skinId, 1, locationId, extra);
                SendNewSkinOpened(context, "chopper", skinId, rarity);
            }
        }

        // PORTED_RVA: 0x584211c
        private static void SendNewSkinOpened(EntityContext context, string action, string skinId, string rarity)
        {
            Dictionary<string, object> extra = new Dictionary<string, object>
            {
                { "value_2", 1 }
            };
            context.AnalyticsManager.CustomTrack(true, true, "skins", action, skinId, 1, rarity, extra);
        }

        // PORTED_RVA: 0x5841c90
        public static void SendNewSkinData(EntityContext context, CharacterSkin skin)
        {
            Dictionary<string, string> associations = context.References.ContentViews["skin_category_to_analytic_action_associations"].ParamsNode.GetDictionaryStringString("characters_skins");
            if (!associations.TryGetValue(skin.ViewDescription.SkinCategory, out string action))
            {
                action = "";
            }

            string rarity = skin.ViewDescription.RareNumber.ToString();
            context.AnalyticsManager.CustomTrack(true, true, "skins", action, skin.Description.Id, 1, rarity);
        }
    }
}
