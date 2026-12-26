// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune.VipWheelOfFortuneObjectContainer
using System;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Gui.WheelOfFortune;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune
{
    public sealed class VipWheelOfFortuneObjectContainer : LyingObjectContainer
    {
        public VipWheelOfFortuneWheelController WheelController;

        [Space]
        public HeaderController Header;
        public TextMeshProUGUI HeaderLineText;
        public Animator LightsAnimator;
        public SfxInstanceController BigRewardSfx;

        [Space]
        public string ContentId;
        public string JackpotSound;
        public string WinSound;
        public string UntranslatableHeaderMessage;

        private readonly int _actionLightWinKey;
        private readonly int _actionLightSpinKey;
        private IEntityContext _context;
        private IResource _coinsResource;

        public event Action SpinAnimationComplete;

        // PORTED_RVA: 0x4af3b18
        // PORTED_RVA: 0x4af3b20
        public VipWheelOfFortuneViewDescription VipWheelOfFortuneViewDescription { get; private set; }

        // PORTED_RVA: 0x4af3b28
        public override void Init(IViewContext viewContext)
        {
            base.Init(viewContext);
            _context = viewContext.EntityContext;
            VipWheelOfFortuneViewDescription = new VipWheelOfFortuneViewDescription(_context.References.ContentViews[ContentId].ParamsNode);
            _coinsResource = _context.Player.Resources[VipWheelOfFortuneViewDescription.WheelsCoinsResourceId];
            WheelController.Init(ViewContext.SoundManager, _context.Player, VipWheelOfFortuneViewDescription);
            UpdateHeaderLineText();
            Header.PlayStart();
            Attach();
        }

        // PORTED_RVA: 0x4af4190
        private void Attach()
        {
            _coinsResource.AmountChanged += OnCoinsAmountChanged;
            WheelController.Complete += OnSpinComplete;
        }

        // PORTED_RVA: 0x4af4374
        public void Spin(int sectorId)
        {
            LightsAnimator.SetTrigger(_actionLightSpinKey);
            WheelController.Spin(sectorId);
        }

        // PORTED_RVA: 0x4af44f0
        public void PlayWin(int sectorId)
        {
            LightsAnimator.SetTrigger(_actionLightWinKey);
            VipSectorViewDescription sector = VipWheelOfFortuneViewDescription.SectorsViewDescriptions[sectorId];
            if (sector.IsJackpot)
            {
                Header.PlayJackpot();
                BigRewardSfx.Play();
                ViewContext.SoundManager.PlaySound(JackpotSound);
            }
            else
            {
                string label = sector.SectorLabel.GetLabel(_context.Player, _context.Player.Context.Arguments);
                if (int.TryParse(label, out _))
                {
                    label = "+" + label;
                }
                Header.PlayBigWin(label);
                ViewContext.SoundManager.PlaySound(WinSound);
            }
        }

        // PORTED_RVA: 0x4af4084
        private void UpdateHeaderLineText()
        {
            HeaderLineText.text = UntranslatableHeaderMessage + (int)_coinsResource.GetAmount();
        }

        // PORTED_RVA: 0x4af4a90
        private void OnCoinsAmountChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateHeaderLineText();
        }

        // PORTED_RVA: 0x4af4a94
        private void OnSpinComplete()
        {
            SpinAnimationComplete?.Invoke();
        }

        // PORTED_RVA: 0x4af4ab0
        private void Detach()
        {
            _coinsResource.AmountChanged -= OnCoinsAmountChanged;
            WheelController.Complete -= OnSpinComplete;
        }

        // PORTED_RVA: 0x4af4c98
        public override void Dispose()
        {
            Detach();
            WheelController.Dispose();
            Header.Dispose();
        }

        // PORTED_RVA: 0x4af4cd4
        public VipWheelOfFortuneObjectContainer()
        {
            UntranslatableHeaderMessage = "VIP Tokens: ";
            _actionLightWinKey = Animator.StringToHash("ActionLightWin");
            _actionLightSpinKey = Animator.StringToHash("ActionLightSpin");
        }
    }
}
