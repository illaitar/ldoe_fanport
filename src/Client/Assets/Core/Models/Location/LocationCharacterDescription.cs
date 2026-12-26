// PORTED_CLASS: Assets.Core.Models.Location.LocationCharacterDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Extensions;
using LocalPackages.Producer.Common.Blackboard;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public class LocationCharacterDescription : TypedDescription
    {
        private readonly List<BlackboardInjectionEntry> _blackboardInjections = new List<BlackboardInjectionEntry>();

        // PORTED_RVA: 0x5cf47ec
        public string Luid { get; }
        // PORTED_RVA: 0x5cf47f4
        public IAmount Amount { get; }
        // PORTED_RVA: 0x5cf47fc
        // PORTED_RVA: 0x5cf4804
        public string SpawnZoneId { get; private set; }
        // PORTED_RVA: 0x5cf480c
        public List<string> Parties { get; }
        // PORTED_RVA: 0x5cf4814
        public Dictionary<string, string> Triggers { get; }

        // PORTED_RVA: 0x5cf481c
        public virtual string Behaviour => string.Empty;

        // PORTED_RVA: 0x5cf4834
        public virtual bool HasPoints => false;

        // PORTED_RVA: 0x5cf4844
        public virtual bool HasReward => false;

        // PORTED_RVA: 0x5cf484c
        public bool HasBlackboardInjections => _blackboardInjections.Count > 0;

        // PORTED_RVA: 0x5cf489c
        public IReadOnlyList<BlackboardInjectionEntry> BlackboardInjections => _blackboardInjections;

        // PORTED_RVA: 0x5cf483c
        public virtual bool HasPoint(string key) => false;

        // PORTED_RVA: 0x5cefd0c
        public LocationCharacterDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Luid = descrNode.GetString("luid", string.Empty);
            Amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue<object>("amount"));
            Parties = descrNode.GetStringList("parties");
            Triggers = descrNode.TryGetDictionary("triggers");
            SpawnZoneId = descrNode.GetString("spawn_zone_id", string.Empty);
            foreach (object obj in descrNode.GetObjectList("blackboard"))
            {
                if (obj is IDictionary<string, object> dict)
                {
                    _blackboardInjections.Add(new BlackboardInjectionEntry(dict));
                }
            }
        }

        // PORTED_RVA: 0x5cf0554
        public virtual CharacterModel Generate(LocationModel location, Vector3 position, float rotation)
        {
            CharacterModel character = location.Characters.AddAvatar(Id, position, location, location.Context.Player, rotation, Luid);
            character.SetTriggerAssociations(Triggers);
            foreach (BlackboardInjectionEntry injection in _blackboardInjections)
            {
                injection.ApplyTo(character, (global::Kefir.Blackboard.Blackboard)null);
            }
            foreach (string party in Parties)
            {
                location.AddToParty(party, character);
            }
            return character;
        }
    }
}
