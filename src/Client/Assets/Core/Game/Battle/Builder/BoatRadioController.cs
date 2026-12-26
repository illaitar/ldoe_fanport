// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BoatRadioController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public sealed class BoatRadioController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _radioTransform;
        [global::UnityEngine.SerializeField]
        private float _replicaTimeOnScreen = 2f;
        private readonly global::System.Collections.Generic.IDictionary<string, string> _radioReplicas = new global::System.Collections.Generic.Dictionary<string, string>();
        private global::Assets.Core.Any.NotifyHud.NotifyHudType _notifyType;
        private global::Assets.Core.Models.Builder.Building.Views.CollectionView _collectionView;
        private global::Assets.Core.Game.Battle.BattleUiController _uiController;

        // PORTED_RVA: 0x4beffec
        public void Init(global::Assets.Core.Models.Content.ContentView contentView, global::Assets.Core.Game.Battle.BattleUiController uiController)
        {
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> kv in global::Extensions.RawNodeExtension.TryGetNode(contentView.ParamsNode, "radio_replicas"))
            {
                _radioReplicas.Add(kv.Key, global::System.Convert.ToString(kv.Value));
            }

            string notifyType = global::Extensions.RawNodeExtension.GetString(contentView.ParamsNode, "notify_type", "");
            if (notifyType == "bad")
            {
                _notifyType = global::Assets.Core.Any.NotifyHud.NotifyHudType.Bad;
            }
            else if (notifyType == "good")
            {
                _notifyType = global::Assets.Core.Any.NotifyHud.NotifyHudType.Good;
            }
            else
            {
                _notifyType = global::Assets.Core.Any.NotifyHud.NotifyHudType.Neutral;
            }

            _uiController = uiController;
        }

        // PORTED_RVA: 0x4bf0710
        public void ShowMessage(string replicaId)
        {
            _uiController.Speech(_radioTransform, _notifyType, global::Assets.Core.Any.NotifyHud.NotifyHudPriority.Great, _radioReplicas[replicaId], _replicaTimeOnScreen);
        }

        // PORTED_RVA: 0x4bf0940
        public override void Dispose()
        {
            _radioReplicas.Clear();
        }

        // PORTED_RVA: 0x4bf09e4
        public BoatRadioController()
        {
        }
    }
}
