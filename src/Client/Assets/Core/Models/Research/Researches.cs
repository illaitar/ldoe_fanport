// PORTED_CLASS: Assets.Core.Models.Research.Researches
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Research
{
    public class Researches : IResearches, ISerializableObject, IModel
    {
        private Player _player;
        private readonly Dictionary<string, IResearch> _researches = new Dictionary<string, IResearch>();

        // PORTED_RVA: 0x5c44d54
        // PORTED_RVA: 0x5c44e04
        public event Action<IResearch> ResearchViewed;

        // PORTED_RVA: 0x5c44eb4
        // PORTED_RVA: 0x5c44f64
        public event Action<IResearch> ResearchDiscovered;

        // PORTED_RVA: 0x5c45014
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c4501c
        // PORTED_RVA: 0x5c45024
        public List<RecipeDescription> SortedRecipes { get; private set; }

        // PORTED_RVA: 0x5c45654
        public IResearch this[string key] => _researches[key];

        // PORTED_RVA: 0x5c4502c
        public Researches(Descriptions<ResearchDescription> researchDescriptions, IDictionary<string, object> initNode)
        {
            IDictionary<string, object> researchesNode = initNode.TryGetNode("researches");
            foreach (KeyValuePair<string, ResearchDescription> kvp in researchDescriptions)
            {
                Research research = new Research(kvp.Value, researchesNode.TryGetNode(kvp.Key));
                _researches.Add(kvp.Key, research);
                research.Viewed += OnResearchViewed;
                research.OnDiscover += OnResearchDiscovered;
            }
        }

        // PORTED_RVA: 0x5c45340
        public void Init(IEntity player)
        {
            _player = (Player)player;
            if (player.Context?.References?.Recipes != null)
            {
                SortedRecipes = player.Context.References.Recipes.Values.ToList();
                SortedRecipes.Sort(SortingOrder);
            }
        }

        // PORTED_RVA: 0x5c45544
        private void OnResearchViewed(IResearch research)
        {
            ResearchViewed?.Invoke(research);
        }

        // PORTED_RVA: 0x5c45560
        private void OnResearchDiscovered(IResearch research)
        {
            ResearchDiscovered?.Invoke(research);
        }

        // PORTED_RVA: 0x5c4557c
        private int SortingOrder(RecipeDescription item1, RecipeDescription item2)
        {
            int order1 = _player.Context.References.RecipesView[item1.Id].Order;
            int order2 = _player.Context.References.RecipesView[item2.Id].Order;
            return order1.CompareTo(order2);
        }

        // PORTED_RVA: 0x5c456ac
        public int Count(Func<IResearch, bool> predicate)
        {
            return _researches.Values.Count(predicate);
        }

        // PORTED_RVA: 0x5c45720
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("researches");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, IResearch> kvp in _researches)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(kvp.Key, kvp.Value);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
