// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.DangerLevelBar.DangerLevelBarController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.DangerLevelBar
{
    public class DangerLevelBarController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Gui.MainUI.DangerLevelBar.DangerLevelBarContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Resources.LimitedResource _dangerLevelResource;
        private global::Assets.Core.Game.Battle.Character.CharacterController _character;
        private global::Assets.Core.Game.Dialogs.Raids.NoiseLevelBarDescription _description;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::Assets.Core.Models.Arguments.Arguments _noisePhraseRequirementArguments;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Raids.NoisePhraseDescription> _unusedPhrases;

        // PORTED_RVA: 0x4cf1260
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController)
        {
            _manager = manager;
            _character = battleController.Characters[battleController.Character];
            _battleController = battleController;
            _dangerLevelResource = manager.LocationsManager.Current.Resources.Get<global::Assets.Core.Models.Resources.LimitedResource>("danger_level");
            _description = new global::Assets.Core.Game.Dialogs.Raids.NoiseLevelBarDescription(manager.References.ContentViews["noise_level_bar"].ParamsNode);
            _unusedPhrases = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Raids.NoisePhraseDescription>(_description.NoisePhrases);
            _noisePhraseRequirementArguments = new global::Assets.Core.Models.Arguments.Arguments();
            _noisePhraseRequirementArguments.AddEntity("location", _battleController.Location);
            _noisePhraseRequirementArguments.AddEntity("character", _battleController.Character);
            _dangerLevelResource.AmountChanged += OnResourceChanged;
            ShowNoiseLevel();
            Container.Animator.Init(GetBarValue());
        }

        // PORTED_RVA: 0x4cf1780
        private void OnResourceChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            if (oldvalue == newvalue && (double)_dangerLevelResource.Maximum != newvalue)
            {
                return;
            }

            Container.Animator.SetAmount(GetBarValue());
            UpdateByResource();
        }

        // PORTED_RVA: 0x4cf170c
        private float GetBarValue()
        {
            return (float)(_dangerLevelResource.GetAmount() / (double)_dangerLevelResource.Maximum);
        }

        // PORTED_RVA: 0x4cf1804
        private void UpdateByResource()
        {
            SayPhrase();
            ShowNoiseLevel();
        }

        // PORTED_RVA: 0x4cf1670
        private void ShowNoiseLevel()
        {
            Container.ShowAnimation.PlayInvert(false, null);
            Container.CurrentDangerLevelLabel.text = ((int)(GetBarValue() * 100f)).ToString();
        }

        // PORTED_RVA: 0x4cf181c
        private void SayPhrase()
        {
            foreach (var phrase in _unusedPhrases)
            {
                if (phrase.Requirement.Check(_manager.Player, _noisePhraseRequirementArguments))
                {
                    _battleController.BattleUiController.Speech(
                        _character.CachedTransform,
                        global::Assets.Core.Any.NotifyHud.NotifyHudType.Good,
                        global::Assets.Core.Any.NotifyHud.NotifyHudPriority.Great,
                        phrase.Phrase,
                        2f,
                        2f,
                        true);
                    _unusedPhrases.Remove(phrase);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4cf1a94
        public override void Dispose()
        {
            Container.ShowAnimation.Stop();
            if (_dangerLevelResource != null)
            {
                _dangerLevelResource.AmountChanged -= OnResourceChanged;
            }
            Container.Animator.Dispose();
        }

        // PORTED_RVA: 0x4cf1b70
        public DangerLevelBarController()
        {
        }
    }
}
