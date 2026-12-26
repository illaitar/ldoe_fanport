// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.Tutorial.TutorialPointController
using Assets.Core.Manager;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint.Tutorial
{
    public class TutorialPointController
    {
        private GameManager _manager;

        private TutorialPointContainer _container;

        private string _contentId;

        private IRequirement _req;

        private ContentView _content;

        // PORTED_RVA: 0x48590cc
        public TutorialPointController(GameManager manager, TutorialPointContainer container, string contentId)
        {
            _manager = manager;
            _container = container;
            _contentId = contentId;
        }

        // PORTED_RVA: 0x485912c
        public void Init()
        {
            _content = _manager.References.ContentViews[_contentId];
            string @string = _content.ParamsNode.GetString("requirement_id", string.Empty);
            _req = _manager.References.Requirements[@string].Requirement;
            bool flag = _req.Check(_manager.Player);
            _container.GlowGo.SetSafeActive(flag);
            _container.NotifyGo.SetSafeActive(flag);
            Attach();
            if (flag)
            {
                _container.NotifyLabel.text = LocalizationManager.GetTermTranslation(_content.Description);
            }
        }

        // PORTED_RVA: 0x485942c
        private void Attach()
        {
            LocalizationManager.OnLocalizeEvent += OnLocalize;
        }

        // PORTED_RVA: 0x48594d0
        private void Detach()
        {
            LocalizationManager.OnLocalizeEvent -= OnLocalize;
        }

        // PORTED_RVA: 0x4859574
        private void OnLocalize()
        {
            if (_req.Check(_manager.Player))
            {
                _container.NotifyLabel.text = LocalizationManager.GetTermTranslation(_content.Description);
            }
        }

        // PORTED_RVA: 0x48596cc
        public void Dispose()
        {
            Detach();
        }
    }
}
