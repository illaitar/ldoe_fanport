// PORTED_CLASS: Models.Model.Stall.Stall
using System;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.StallDescription;
using Models.Model.StallItems;
using Models.Model.StallSkins;

namespace Models.Model.Stall
{
    public class Stall : DescribedModel<IStallDescription>, IStall, IDescribedModel<IStallDescription>, IModel, IProperty, IIdentified, IDescribed<IStallDescription>
    {
        private readonly BoolProperty _isLocked = new BoolProperty("is_locked", false);
        private readonly IStallItems _items;
        private readonly StringProperty _title = new StringProperty("title");
        private readonly LongProperty _titleCooldownTs = new LongProperty("title_cooldown_ts", 0L);
        private readonly LongProperty _views = new LongProperty("views", 0L);
        private readonly LongProperty _likes = new LongProperty("likes", 0L);
        private readonly StringProperty _tagName = new StringProperty("tag_name");
        private readonly LongProperty _tagIndex = new LongProperty("tag_index", 0L);
        private readonly IntProperty _popularity = new IntProperty("popularity", 0);
        private readonly IntProperty _availableSlots = new IntProperty("available_slots", 0);
        private readonly LongProperty _buyTs = new LongProperty("buy_ts", 0L);
        private readonly ReferenceProperty<IStallSkinDescription> _skin;

        // PORTED_RVA: 0x8b43be8
        // PORTED_RVA: 0x8b43c98
        public event Action<IStall, bool, bool> LockedChanged;

        // PORTED_RVA: 0x8b43d48
        // PORTED_RVA: 0x8b43df8
        public event Action<IStall, string, string> TitleChanged;

        // PORTED_RVA: 0x8b43ea8
        // PORTED_RVA: 0x8b43f58
        public event Action<IStall, long, long> TitleCooldownTsChanged;

        // PORTED_RVA: 0x8b44008
        // PORTED_RVA: 0x8b440b8
        public event Action<IStall, long, long> ViewsChanged;

        // PORTED_RVA: 0x8b44168
        // PORTED_RVA: 0x8b44218
        public event Action<IStall, long, long> LikesChanged;

        // PORTED_RVA: 0x8b442c8
        // PORTED_RVA: 0x8b44378
        public event Action<IStall, string, string> TagNameChanged;

        // PORTED_RVA: 0x8b44428
        // PORTED_RVA: 0x8b444d8
        public event Action<IStall, long, long> TagIndexChanged;

        // PORTED_RVA: 0x8b44588
        // PORTED_RVA: 0x8b44638
        public event Action<IStall, int, int> PopularityChanged;

        // PORTED_RVA: 0x8b446e8
        // PORTED_RVA: 0x8b44798
        public event Action<IStall, int, int> AvailableSlotsChanged;

        // PORTED_RVA: 0x8b44848
        // PORTED_RVA: 0x8b448f8
        public event Action<IStall, IStallSkinDescription, IStallSkinDescription> SkinChanged;

        // PORTED_RVA: 0x8b44d20
        public bool IsLocked => _isLocked.Value;

        // PORTED_RVA: 0x8b44d68
        public IStallItems Items => _items;

        // PORTED_RVA: 0x8b44d70
        public string Title => _title.Value;

        // PORTED_RVA: 0x8b44db8
        public long TitleCooldownTs => _titleCooldownTs.Value;

        // PORTED_RVA: 0x8b44e00
        public long Views => _views.Value;

        // PORTED_RVA: 0x8b44e48
        public long Likes => _likes.Value;

        // PORTED_RVA: 0x8b44e90
        public string TagName => _tagName.Value;

        // PORTED_RVA: 0x8b44ed8
        public long TagIndex => _tagIndex.Value;

        // PORTED_RVA: 0x8b44f20
        public int Popularity => _popularity.Value;

        // PORTED_RVA: 0x8b44f68
        public int AvailableSlots => _availableSlots.Value;

        // PORTED_RVA: 0x8b44fb0
        public IStallSkinDescription Skin => _skin.Value ?? _description.DefaultSkin;

        // PORTED_RVA: 0x8b401ec
        public Stall(string id, IEntity entity, IStallDescription description)
            : base(id, entity, description)
        {
            _items = new StallItems.StallItems("items", entity);
            _skin = new ReferenceProperty<IStallSkinDescription>("skin", entity.Context.References.Get<IStallSkinDescription>("stall_skins"));
            _data.AddProperty(_isLocked);
            _data.AddProperty(_items);
            _data.AddProperty(_title);
            _data.AddProperty(_titleCooldownTs);
            _data.AddProperty(_views);
            _data.AddProperty(_likes);
            _data.AddProperty(_tagName);
            _data.AddProperty(_tagIndex);
            _data.AddProperty(_popularity);
            _data.AddProperty(_availableSlots);
            _data.AddProperty(_buyTs);
            _data.AddProperty(_skin);
            _isLocked.Updated += OnLockedUpdated;
            _title.Updated += OnTitleUpdated;
            _titleCooldownTs.Updated += OnTitleCooldownTsUpdated;
            _views.Updated += OnViewsUpdated;
            _likes.Updated += OnLikesUpdated;
            _tagName.Updated += OnTagNameUpdated;
            _tagIndex.Updated += OnTagIndexUpdated;
            _popularity.Updated += OnPopularityUpdated;
            _availableSlots.Updated += OnAvailableSlotsUpdated;
            _skin.Updated += OnSkinUpdated;
        }

        // PORTED_RVA: 0x8b449a8
        private void OnSkinUpdated(IStallSkinDescription oldValue, IStallSkinDescription newValue)
        {
            CallSkinChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44a00
        private void OnAvailableSlotsUpdated(int oldValue, int newValue)
        {
            CallAvailableSlotsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44a58
        private void OnPopularityUpdated(int oldValue, int newValue)
        {
            CallPopularityChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44ab0
        private void OnLockedUpdated(bool oldValue, bool newValue)
        {
            CallLockedChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44b10
        private void OnTitleUpdated(string oldValue, string newValue)
        {
            CallTitleChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44b68
        private void OnTitleCooldownTsUpdated(long oldValue, long newValue)
        {
            CallTitleCooldownTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44bc0
        private void OnViewsUpdated(long oldValue, long newValue)
        {
            CallViewsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44c18
        private void OnLikesUpdated(long oldValue, long newValue)
        {
            CallLikesChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44c70
        private void OnTagNameUpdated(string oldValue, string newValue)
        {
            CallTagNameChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44cc8
        private void OnTagIndexUpdated(long oldValue, long newValue)
        {
            CallTagIndexChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44ae0
        private void CallLockedChanged(bool oldValue, bool newValue)
        {
            LockedChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44b3c
        private void CallTitleChanged(string oldValue, string newValue)
        {
            TitleChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44b94
        private void CallTitleCooldownTsChanged(long oldValue, long newValue)
        {
            TitleCooldownTsChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44bec
        private void CallViewsChanged(long oldValue, long newValue)
        {
            ViewsChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44c44
        private void CallLikesChanged(long oldValue, long newValue)
        {
            LikesChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44c9c
        private void CallTagNameChanged(string oldValue, string newValue)
        {
            TagNameChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44cf4
        private void CallTagIndexChanged(long oldValue, long newValue)
        {
            TagIndexChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44a84
        private void CallPopularityChanged(int oldValue, int newValue)
        {
            PopularityChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b44a2c
        private void CallAvailableSlotsChanged(int oldValue, int newValue)
        {
            AvailableSlotsChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b449d4
        private void CallSkinChanged(IStallSkinDescription oldValue, IStallSkinDescription newValue)
        {
            SkinChanged?.Invoke(this, oldValue, newValue);
        }
    }
}
