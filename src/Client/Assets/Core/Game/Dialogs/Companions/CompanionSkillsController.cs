// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionSkillsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Common.ReactCore;
using Common.ReactCoreExtensions.Controllers;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionSkillsController : IController
    {
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;
        private readonly ControllersCollection _controllers = new ControllersCollection();
        private readonly List<CompanionSkillSlotController> _slots = new List<CompanionSkillSlotController>();
        private string _companionId;

        // PORTED_RVA: 0x5304db4
        public CompanionSkillsController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x5310f68
        public void Activate()
        {
            _model.Changed.OnCall += Draw;
            Draw();
        }

        // PORTED_RVA: 0x5311150
        public void Deactivate()
        {
            _model.Changed.OnCall -= Draw;
            ClearSlots();
        }

        // PORTED_RVA: 0x5311000
        private void Draw()
        {
            if (_companionId != _model.CompanionId)
            {
                CreateSlots();
            }

            foreach (CompanionSkillSlotController slot in _slots)
            {
                slot.Draw();
            }
        }

        // PORTED_RVA: 0x531127c
        // PORTED_RVA: 0x53118d0
        private void CreateSlots()
        {
            ClearSlots();
            _companionId = _model.CompanionId;
            if (_view.SkillSlotTemplate == null)
            {
                return;
            }

            if (!_model.Companions.TryGetDescription(_companionId, out CompanionDescription description))
            {
                return;
            }

            foreach (CompanionSkillDescription skill in description.Skills.Values.OrderBy(skill => skill.UnlockRank))
            {
                CompanionSkillSlotContainer slot = UiToolkitViewUtils.Clone<CompanionSkillSlotContainer>(_view.SkillSlotTemplate, _view.Skills);
                slot.Build();
                _slots.Add(new CompanionSkillSlotController(_manager, _model, skill, slot));
            }

            _controllers.Create(_slots);
            _controllers.Activate();
        }

        // PORTED_RVA: 0x53111e8
        private void ClearSlots()
        {
            _controllers.Deactivate();
            _controllers.Clear();
            _slots.Clear();
            _companionId = null;
        }
    }
}
