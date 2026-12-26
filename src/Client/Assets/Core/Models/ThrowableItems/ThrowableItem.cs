// PORTED_CLASS: Assets.Core.Models.ThrowableItems.ThrowableItem
using System;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.ThrowableItems
{
    public class ThrowableItem : LocationObjectModel
    {
        private bool _wasGrounded;
        private readonly int _groundLayer;
        private const string ThrowableId = "throwable_";

        public event Action<ThrowableItem, int> OnEnterCollision;
        public event Action<ThrowableItem> OnItemGrounded;
        public event Action<ThrowableItem> OnImpacted;

        public bool WasImpacted { get; private set; }

        // PORTED_RVA: 0x5b9d058
        public ThrowableItem(string id, EntityContext context, CharacterModel owner, LocationObjectDescription description)
            : base(ThrowableId + id, context, description, EmptyRaw.Default)
        {
            AddProperty("position", new Vector3Property(Vector3.zero));
            AddProperty("rotation", new Vector3Property(Vector3.zero));
            AddProperty("drown", new BoolProperty(false));
            AddProperty("states", new global::Assets.Core.Models.States.States(this, new Descriptions<IStateDescription>(), EmptyRaw.Default));
            AddProperty("owner", owner);
            AddProperty("time", new FloatProperty(0f));
            _groundLayer = LayerMask.NameToLayer("Ground");
        }

        // PORTED_RVA: 0x5b9d4a4
        public void CallEnterCollision(int layer)
        {
            if (_groundLayer == layer && !_wasGrounded)
            {
                _wasGrounded = true;
                OnItemGrounded?.Invoke(this);
            }

            OnEnterCollision?.Invoke(this, layer);
        }

        // PORTED_RVA: 0x5b9d520
        public void Land()
        {
            if (!_wasGrounded)
            {
                _wasGrounded = true;
                OnItemGrounded?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x5b9d550
        public override void Serialize(ISerializeWriter writer)
        {
        }

        // PORTED_RVA: 0x5b9d554
        public void SetWasImpacted()
        {
            WasImpacted = true;
            OnImpacted?.Invoke(this);
        }
    }
}
