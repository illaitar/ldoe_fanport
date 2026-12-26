// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.GramophoneWorkbench
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Builder.Workbench
{
    public sealed class GramophoneWorkbench : Workbench<GramophoneWorkbenchDescription>
    {
        private string _lastPlayedTrigger;

        // PORTED_RVA: 0x5e82fc0
        private GramophoneRecipeDescription _gramophoneRecipe => Recipe as GramophoneRecipeDescription;

        // PORTED_RVA: 0x5e8302c
        public GramophoneWorkbench(string guid, EntityContext context, GramophoneWorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
            _lastPlayedTrigger = initNode.GetString("last_played_trigger");
        }

        // PORTED_RVA: 0x5e83124
        public void OnBuildingAttach()
        {
            if (Working && Recipe != null)
            {
                SetTrigger();
            }
        }

        // PORTED_RVA: 0x5e83210
        protected override void OnCreationInit()
        {
        }

        // PORTED_RVA: 0x5e83214
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            return true;
        }

        // PORTED_RVA: 0x5e832c4
        protected override void OnAttach()
        {
        }

        // PORTED_RVA: 0x5e832c8
        protected override void OnDetach()
        {
        }

        // PORTED_RVA: 0x5e832cc
        protected override void OnStarted()
        {
            base.OnStarted();
            SetTrigger();
            SendSetTriggerAnalytics();
        }

        // PORTED_RVA: 0x5e83188
        private void SetTrigger()
        {
            _lastPlayedTrigger = _gramophoneRecipe?.LocationSoundTrigger;
            if (!string.IsNullOrEmpty(_lastPlayedTrigger))
            {
                Context.Location.SetTrigger(_lastPlayedTrigger, true);
            }
        }

        // PORTED_RVA: 0x5e83324
        private void SendSetTriggerAnalytics()
        {
            if (_description.SendTriggerAnalytics && !string.IsNullOrEmpty(_lastPlayedTrigger))
            {
                Context.AnalyticsManager.CustomTrack(true, true, "builder", "use_furniture", _description.AnalyticsTriggerLabel, 1, _lastPlayedTrigger);
            }
        }

        // PORTED_RVA: 0x5e833e0
        protected override void OnStopped()
        {
            base.OnStopped();
            if (!string.IsNullOrEmpty(_lastPlayedTrigger))
            {
                Context.Location.SetTrigger(_lastPlayedTrigger, false);
            }
        }

        // PORTED_RVA: 0x5e83470
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("last_played_trigger", _lastPlayedTrigger);
            writer.NextValue();
            SerializeWorkbench(writer);
            writer.WriteDictionaryEnd();
        }
    }
}
