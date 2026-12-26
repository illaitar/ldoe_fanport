// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions.EventPremiumDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions
{
    public sealed class EventPremiumDialogDescription : Description
    {
        public string TitleTerm { get; }
        public string DescriptionTerm { get; }
        public EventPremiumCardDescription SilverCard { get; }
        public EventPremiumCardDescription GoldCard { get; }

        // PORTED_RVA: 0x4f90968
        public EventPremiumDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TitleTerm = descrNode.GetString("title_term", string.Empty);
            DescriptionTerm = descrNode.GetString("description_term", string.Empty);

            IDictionary<string, object> silverCardNode = descrNode.TryGetNode("silver_card");
            if (silverCardNode != null)
            {
                SilverCard = new EventPremiumCardDescription("silver_card", silverCardNode);
            }

            IDictionary<string, object> goldCardNode = descrNode.TryGetNode("gold_card");
            if (goldCardNode != null)
            {
                GoldCard = new EventPremiumCardDescription("gold_card", goldCardNode);
            }
        }

        // PORTED_RVA: 0x4f90cec
        public CardsVisibilityState GetCardsVisibilityState()
        {
            if (SilverCard != null)
            {
                return GoldCard != null ? CardsVisibilityState.Both : CardsVisibilityState.OnlySilver;
            }

            if (GoldCard != null)
            {
                return CardsVisibilityState.OnlyGold;
            }

            throw new ArgumentOutOfRangeException();
        }
    }
}
