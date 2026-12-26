// PORTED_CLASS: Assets.Core.Game.Dialogs.Bestiary.BestiaryPageController
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Client.Models.Bestiary;
using Client.UI.Common.QuestView;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Bestiary
{
    public class BestiaryPageController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly BestiaryPageContainer _container;
        private readonly string _takeRewardSound;
        private BestiaryQuestViewControllers _bestiaryQuestViewControllers;
        private IBestiaryPageModel _currentModel;

        // PORTED_RVA: 0x52a98c0
        public BestiaryPageController(GameManager manager, BestiaryPageContainer container, string takeRewardSound)
        {
            _manager = manager;
            _container = container;
            _takeRewardSound = takeRewardSound;
        }

        // PORTED_RVA: 0x52a9920
        protected override void OnActivate()
        {
            _container.Button.onClick.AddListener(OnMainQuestRewardClick);
        }

        // PORTED_RVA: 0x52a99b8
        public void SetPage(IBestiaryPageModel model)
        {
            _currentModel = model;
            _bestiaryQuestViewControllers?.Deactivate();
            _bestiaryQuestViewControllers = new BestiaryQuestViewControllers(
                _manager,
                _container.QuestTemplate,
                _container.QuestRoot,
                _currentModel.GetSimpleQuests(_manager),
                _currentModel,
                _takeRewardSound);
            _bestiaryQuestViewControllers.Activate();
            UpdatePage();
        }

        // PORTED_RVA: 0x52a9b2c
        private void UpdatePage()
        {
            if (_currentModel == null)
            {
                return;
            }

            _container.SetName(LocalizationManager.GetTermTranslation(_currentModel.Description.Name));
            _container.SetImage(_manager.LoadManager.GetSprite(_currentModel.Description.PageSprite));
            _container.SetShortDescription(LocalizationManager.GetTermTranslation(_currentModel.Description.ShortDescription));
            _container.SetQuestDescription(_currentModel.GetLocalizedMainQuestDescription(_manager));
            _container.SetReward(_manager, _currentModel.GetMainQuest(_manager).RewardInfo.GetInfo().First());
            _container.SetDescription(_currentModel.GetLocalizedDescriptions());
            SetQuestState(_currentModel);
        }

        // PORTED_RVA: 0x52a9f70
        private void SetQuestState(IBestiaryPageModel model)
        {
            int state;
            if (model.IsAwarded(model.Description.MainQuestId))
            {
                state = 3;
            }
            else if (model.IsCompleted())
            {
                state = 2;
            }
            else if (model.IsMainQuestActive())
            {
                state = 1;
            }
            else
            {
                state = 0;
            }

            _container.SetQuestState(state);
        }

        // PORTED_RVA: 0x52aa188
        private void OnMainQuestRewardClick()
        {
            if (_currentModel == null)
            {
                return;
            }

            if (_currentModel.TryAwardQuestReward(_currentModel.Description.MainQuestId, _manager))
            {
                _manager.SoundManager.PlaySound(_takeRewardSound);
                UpdatePage();
            }
        }

        // PORTED_RVA: 0x52aa2dc
        protected override void OnDeactivate()
        {
            _container.Button.onClick.RemoveListener(OnMainQuestRewardClick);
            _bestiaryQuestViewControllers.Deactivate();
            _container.DisposeReward();
        }
    }
}
