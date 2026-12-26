// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Core.BunkersModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Core
{
    public class BunkersModel : IPanelModel, IModel, ISerializableObject
    {
        private readonly EntityContext _context;
        private readonly BunkersDescription _description;
        private readonly IExperienceResource _experience;
        private int _countNotify;
        private bool _isAlreadyAvailable;

        // PORTED_RVA: 0x52ecd74
        // PORTED_RVA: 0x52ece24
        public event Action<IPanelModel> ModelUpdated;

        // PORTED_RVA: 0x52e7f54
        // PORTED_RVA: 0x52eced4
        public event Action LevelUp;

        // PORTED_RVA: 0x52e7ff0
        // PORTED_RVA: 0x52ecf70
        public event Action ChestTimeFinished;

        // PORTED_RVA: 0x52e6fc8
        public string Id => "bunkers";

        // PORTED_RVA: 0x52ed00c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x52ed014
        public bool IsInit { get; }

        // PORTED_RVA: 0x52ed01c
        // PORTED_RVA: 0x52ed024
        public bool IsPanelInDefaultState
        {
            get => true;
            set { }
        }

        // PORTED_RVA: 0x52ed028
        public int GetCountNotify()
        {
            return _countNotify;
        }

        // PORTED_RVA: 0x52e81e8
        public void SetCountNotify(int value)
        {
            _countNotify = value;
            ModelUpdated?.Invoke(this);
        }

        // PORTED_RVA: 0x52e7b50
        public BunkersModel(EntityContext context, BunkersDescription description, IDictionary<string, object> initNode)
        {
            IsInit = true;
            _context = context;
            _description = description;
            _experience = _description.GetExperienceResource(_context.Player);
            _countNotify = initNode.GetInt("count_notify", 0);
            _isAlreadyAvailable = initNode.GetBool("is_already_available", false);
            Attach();
        }

        // PORTED_RVA: 0x52e808c
        public BunkersModel()
        {
            IsInit = false;
        }

        // PORTED_RVA: 0x52ed030
        private void Attach()
        {
            _experience.LevelChanged += OnLevelChanged;
            _context.ModelView.SecondsRate.OnTick += OnTick;
        }

        // PORTED_RVA: 0x52ed18c
        private void OnLevelChanged(IResource resource, int oldvalue, int newvalue)
        {
            if (oldvalue < newvalue)
            {
                LevelUp?.Invoke();
            }
        }

        // PORTED_RVA: 0x52ed1b0
        private void OnTick()
        {
            if (_isAlreadyAvailable)
            {
                return;
            }

            if (_description.AvailableToCollectRequirement.Check(_context.Player, _context.Arguments))
            {
                _isAlreadyAvailable = true;
                ChestTimeFinished?.Invoke();
            }
        }

        // PORTED_RVA: 0x52ed2d0
        public void ResetNotify()
        {
            _countNotify = 0;
            ModelUpdated?.Invoke(this);
            _isAlreadyAvailable = false;
        }

        // PORTED_RVA: 0x52ed304
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("count_notify", _countNotify);
            writer.NextValue();
            writer.WriteKeyValue("is_already_available", _isAlreadyAvailable);
            writer.WriteDictionaryEnd();
        }
    }
}
