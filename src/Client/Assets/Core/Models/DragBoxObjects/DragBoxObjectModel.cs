// PORTED_CLASS: Assets.Core.Models.DragBoxObjects.DragBoxObjectModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DragBoxObjects
{
    public sealed class DragBoxObjectModel : global::Assets.Core.Models.Entity.Entity, ILocationObject, IUIdentified, ICacheParams
    {
        private const string MinimapPointerExploredKey = "minimap_pointer_explored";
        private IDurabilityInventoryStack _stack;
        private TagInventoryCell _dragBoxCell;
        private readonly ITsNow _tsNow;
        private readonly DragBoxObjectDescription _description;
        private readonly PrimitiveProperty<bool> _taken;
        private double _lastTsUpdate;
        private int _pause;

        public event LocationObjectHandler OnPreEnter;
        public event DragBoxObjectHandler Changed;
        public event LocationObjectHandler OnEnter;
        public event LocationObjectHandler OnStay;
        public event LocationObjectHandler OnExit;
        public event LocationObjectHandler OnUse;
        public event LocationObjectHandler OnAttack;
        public event Action DataChanged;

        public string UId { get; private set; }

        // PORTED_RVA: 0x5dfa0e8
        public string LocationObjectId => Id;

        // PORTED_RVA: 0x5dfa0f0
        public string DragBoxObjectId => _description.Id;

        public Vector3 Position { get; private set; }
        public Vector3 Rotation { get; private set; }

        // PORTED_RVA: 0x5dfa138
        // PORTED_RVA: 0x5dfa154
        public bool Taken
        {
            get => _taken.Value;
            private set => _taken.Value = value;
        }

        // PORTED_RVA: 0x5dfa174
        public bool Broken => _stack == null || _stack.Durability == 0;

        public bool PositionWasSet { get; private set; }
        public bool CooldownStarted { get; }
        public bool IsMinimapPointerExplored { get; private set; }

        // PORTED_RVA: 0x5dfa250
        public double Durability => _stack != null ? _stack.Durability : 0.0;

        // PORTED_RVA: 0x5dfa300
        public DragBoxObjectModel(string id, EntityContext context, ITsNow tsNow, DragBoxObjectDescription description, IDictionary<string, object> initNode) : base(id, context)
        {
            _tsNow = tsNow;
            _description = description;
            _taken = new BoolProperty(false);
            _properties["taken"] = _taken;
            CooldownStarted = initNode.GetBool("cooldown_started", false);
            IsMinimapPointerExplored = initNode.GetBool(MinimapPointerExploredKey, false);
            _lastTsUpdate = initNode.GetDouble("last_ts_update", 0.0);
            List<float> posList = initNode.GetFloatList("position");
            PositionWasSet = initNode.GetBool("set_position", false);
            Vector3 position;
            if (!PositionWasSet && (posList.Count < 3 || (posList[0] == 0f && posList[1] == 0f && posList[2] == 0f)))
            {
                position = Vector3.zero;
            }
            else
            {
                PositionWasSet = true;
                position = new Vector3(posList[0], posList[1], posList[2]);
            }
            List<float> rotList = initNode.GetFloatList("rotation");
            Vector3 rotation = PositionWasSet ? new Vector3(rotList[0], rotList[1], rotList[2]) : Vector3.zero;
            InnerSetPosition(position, rotation);
            InventoryStackDescription stackDesc = _description.StackDescription;
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(stackDesc.Type, stackDesc.Id, stackDesc, initNode.TryGetNode("stack"));
            InitDragBoxCell(stack);
            RecalculateDurability();
            UId = id;
        }

        // PORTED_RVA: 0x5dfafb0
        public DragBoxObjectModel(EntityContext context, IInventoryStack stack, ITsNow tsNow, DragBoxObjectDescription description) : base(stack.Id, context)
        {
            _tsNow = tsNow;
            _description = description;
            _taken = new BoolProperty(false);
            _properties["taken"] = _taken;
            CooldownStarted = true;
            _lastTsUpdate = _tsNow.Now;
            PositionWasSet = false;
            InnerSetPosition(Vector3.zero, Vector3.zero);
            InitDragBoxCell(stack);
        }

        // PORTED_RVA: 0x5dfb258
        public void MarkMinimapPointerAsExplored()
        {
            if (!IsMinimapPointerExplored)
            {
                IsMinimapPointerExplored = true;
                MarkChanged();
                CallDataChanged();
            }
        }

        // PORTED_RVA: 0x5dfaa2c
        private void InitDragBoxCell(IInventoryStack stack)
        {
            _stack = (IDurabilityInventoryStack)stack;
            SetSerializable(true);
            if (_stack.HasBehaviours)
            {
                _stack.InitBehaviours(_context, this);
            }
            TagInventoryCellDescription cellDesc = new TagInventoryCellDescription("0", EmptyRaw.Default);
            _dragBoxCell = AddProperty("cell", new TagInventoryCell(this, "", 0, cellDesc, false, EmptyRaw.Default));
            _dragBoxCell.Add(_stack);
            _dragBoxCell.StackRemoved += OnDragBoxStackRemoved;
        }

        // PORTED_RVA: 0x5dfb37c
        private void OnDragBoxStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            if (_stack.HasBehaviours)
            {
                _stack.DisposeBehaviours(this);
            }
            _stack = null;
            SetSerializable(false);
            CallChanged();
        }

        // PORTED_RVA: 0x5dfb4f8
        public void SetUId(string uid)
        {
            UId = uid;
        }

        // PORTED_RVA: 0x6619b10
        public T GetProperty<T>(string key)
        {
            if (_properties.TryGetValue(key, out IModel model))
            {
                return (T)model;
            }
            throw new Exception("Missing property - " + key);
        }

        // PORTED_RVA: 0x6619e40
        public bool TryGetProperty<T>(string key, out T property)
        {
            if (_properties.TryGetValue(key, out IModel model))
            {
                property = (T)model;
                return true;
            }
            property = default;
            return false;
        }

        // PORTED_RVA: 0x5dfb500
        public bool CallPreEnter(ILocationObject owner)
        {
            return OnPreEnter != null && OnPreEnter(owner);
        }

        // PORTED_RVA: 0x5dfb520
        public bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x5dfb540
        public bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x5dfb560
        public bool CallOnStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x5dfb580
        public bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x5dfb5a0
        public bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x5dfb360
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x5dfaddc
        public void RecalculateDurability()
        {
            double delta = _tsNow.Now - _lastTsUpdate;
            int intDelta = (int)delta;
            UpdateDurability(intDelta);
            _lastTsUpdate -= delta - intDelta;
            _properties["broken"] = new NonSerializableProperty<bool>(Broken);
        }

        // PORTED_RVA: 0x5dfb7f8
        public bool TakeCheck(IEntity character)
        {
            if (Taken)
            {
                return false;
            }
            return Broken ? _description.BrokenTakeRequirement.Check(character) : _description.TakeRequirement.Check(character);
        }

        // PORTED_RVA: 0x5dfb928
        public bool HasBrokenReward()
        {
            return !(_description.BrokenReward is EmptyReward);
        }

        // PORTED_RVA: 0x5dfb9b0
        public void Take(IEntity character)
        {
            if (!TakeCheck(character))
            {
                return;
            }
            Taken = true;
            if (!Broken)
            {
                ((CharacterModel)character).DragBox.Add(_stack);
                _dragBoxCell.Clear();
            }
            else
            {
                _description.BrokenReward.Award(character);
            }
            CallChanged();
        }

        // PORTED_RVA: 0x5dfa8dc
        private void InnerSetPosition(Vector3 position, Vector3 rotation)
        {
            Position = new Vector3(position.x, 0f, position.z);
            Rotation = rotation;
            _properties["position"] = new NonSerializableProperty<Vector3>(Position);
        }

        // PORTED_RVA: 0x5dfbb94
        public void SetPosition(Vector3 position, Vector3 rotation)
        {
            PositionWasSet = true;
            InnerSetPosition(position, rotation);
        }

        // PORTED_RVA: 0x5dfb4d8
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5dfb298
        private static void MarkChanged()
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5dfbba0
        public void Pause(int val)
        {
            _pause = val;
        }

        // PORTED_RVA: 0x5dfbba8
        public void SetBounds(Bounds bounds)
        {
            _properties["bounds"] = new BoundsProperty(bounds, true);
        }

        // PORTED_RVA: 0x5dfb5c0
        public void UpdateDurability(int delta)
        {
            if (_pause == 0)
            {
                if (CooldownStarted && delta > 0 && Durability > 0.0)
                {
                    _lastTsUpdate = _tsNow.Now;
                    if (_description.IsUpdateDurability && _stack != null)
                    {
                        _stack.ChangeDurability(-delta);
                    }
                    if (_stack != null)
                    {
                        _stack.UpdateBehaviours(_context, _dragBoxCell, Time.deltaTime);
                    }
                    CallChanged();
                }
            }
            if (_pause > 0)
            {
                _pause--;
            }
        }

        // PORTED_RVA: 0x5dfbcc4
        public void InitCacheComponent(LocationModel locationModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5dfbcc8
        public void ClearCacheComponent(LocationModel locationModel)
        {
        }

        // PORTED_RVA: 0x5dfbccc
        public void SetProperty(string usePoint, IProperty property)
        {
            _properties[usePoint] = property;
        }

        // PORTED_RVA: 0x5dfbd2c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("cooldown_started", CooldownStarted);
            writer.NextValue();
            writer.WriteKeyValue("last_ts_update", _lastTsUpdate);
            writer.NextValue();
            writer.WriteKeyValue("position", Position);
            writer.NextValue();
            writer.WriteKeyValue("rotation", Rotation);
            writer.NextValue();
            writer.WriteKeyValue("stack", _stack);
            writer.NextValue();
            writer.WriteKeyValue("set_position", PositionWasSet);
            writer.NextValue();
            writer.WriteKeyValue(MinimapPointerExploredKey, IsMinimapPointerExplored);
            writer.WriteDictionaryEnd();
        }
    }
}
