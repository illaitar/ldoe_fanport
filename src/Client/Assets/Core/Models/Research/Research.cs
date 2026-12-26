// PORTED_CLASS: Assets.Core.Models.Research.Research
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Research
{
    public class Research : IResearch, ISerializableObject
    {
        private readonly IResearchDescription _description;

        // PORTED_RVA: 0x5c438e8
        // PORTED_RVA: 0x5c43984
        public event ResearchHandler OnDiscover;

        // PORTED_RVA: 0x5c43a20
        // PORTED_RVA: 0x5c43abc
        public event ResearchHandler Viewed;

        // PORTED_RVA: 0x5c43b58
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c43b60
        public IResearchDescription Description => _description;

        // PORTED_RVA: 0x5c43b68
        // PORTED_RVA: 0x5c43b70
        public bool Discovered { get; private set; }

        // PORTED_RVA: 0x5c43b78
        // PORTED_RVA: 0x5c43b80
        public bool IsNew { get; private set; }

        // PORTED_RVA: 0x5c43b88
        public Research(IResearchDescription description, IDictionary<string, object> initNode)
        {
            _description = description;
            IsNew = initNode.GetBool("is_new", true);
            Discovered = initNode.GetBool("discovered", !description.Discover);
        }

        // PORTED_RVA: 0x5c43cc0
        public void Discover(IEntity player)
        {
            Discovered = true;
            _description.Reward.Award(player, null);
            CallOnDiscover();
        }

        // PORTED_RVA: 0x5c43e20
        public RecipeState GetRecipeState(Player player)
        {
            if (!Discovered)
            {
                return RecipeState.NotAvailable;
            }
            if (!_description.Requirement.Check(player, null))
            {
                return RecipeState.NotAvailable;
            }
            return CheckIsNew(player) ? RecipeState.NewNotViewed : RecipeState.Viewed;
        }

        // PORTED_RVA: 0x5c43f70
        public bool CheckIsNew(Player player)
        {
            if (!Discovered || !IsNew)
            {
                return false;
            }
            if (!_description.Requirement.Check(player, null))
            {
                return false;
            }
            return _description.CheckShow(player);
        }

        // PORTED_RVA: 0x5c44128
        public void SetViewed()
        {
            if (!Discovered)
            {
                return;
            }
            IsNew = false;
            Viewed?.Invoke(this);
            MarkChanged();
        }

        // PORTED_RVA: 0x5c44228
        public bool Check(IEntity player)
        {
            return _description.Requirement.Check(player, null) && _description.Price.Check(player, null, 1);
        }

        // PORTED_RVA: 0x5c44450
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            if (!IsNew)
            {
                writer.WriteKeyValue("is_new", false);
            }
            if (Discovered)
            {
                if (!IsNew)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue("discovered", Discovered);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5c43df8
        private void CallOnDiscover()
        {
            OnDiscover?.Invoke(this);
            MarkChanged();
        }

        // PORTED_RVA: 0x5c44160
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }
    }
}
