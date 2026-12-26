// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.BuilderEventPointsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Resources;
using Extensions;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI
{
    public class BuilderEventPointsController : ControllerBase
    {
        [SerializeField]
        private GameObject RootGo;
        [SerializeField]
        private CustomText PointsText;
        private bool _work;
        private IResource _resource;

        // PORTED_RVA: 0x4cc7aa4
        public void Init(GameManager manager)
        {
            IDictionary<string, object> paramsNode = manager.References.ContentViews["builer_event_points"].ParamsNode;
            IDictionary<string, object> reqNode = paramsNode.GetNode("work_requirement");
            IRequirement requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", ""), new object[] { reqNode });
            Arguments arguments = new Arguments();
            arguments.AddEntity("player", manager.Player);
            arguments.AddEntity("location", manager.LocationsManager.Current);
            _work = requirement.Check(manager.Player, arguments);
            if (_work)
            {
                _resource = manager.Player.Resources.Get<IResource>(paramsNode.GetString("resource_id", ""));
                _resource.AmountChanged += OnPointsUpdated;
                DrawPoints((int)_resource.GetAmount());
            }

            RootGo.SetActive(_work);
        }

        // PORTED_RVA: 0x4cc8018
        private void OnPointsUpdated(IResource resource, double oldvalue, double newvalue)
        {
            DrawPoints((int)newvalue);
        }

        // PORTED_RVA: 0x4cc7fd8
        private void DrawPoints(int value)
        {
            PointsText.text = value.ToString();
        }

        // PORTED_RVA: 0x4cc8034
        public override void Dispose()
        {
            if (!_work)
            {
                return;
            }

            _resource.AmountChanged -= OnPointsUpdated;
        }

        // PORTED_RVA: 0x4cc8134
        public BuilderEventPointsController()
        {
        }
    }
}
