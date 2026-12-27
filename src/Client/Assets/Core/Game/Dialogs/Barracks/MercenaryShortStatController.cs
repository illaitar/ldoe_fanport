// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryShortStatController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryShortStatController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryStatController statController;
        private global::Assets.Core.Manager.GameManager _gameManager;

        // PORTED_RVA: 0x52b5fec
        public void Init(global::Assets.Core.Manager.GameManager gameManager)
        {
            _gameManager = gameManager;
            statController.Init(_gameManager);
        }

        // PORTED_RVA: 0x52b8948
        public void ShowMercenaryStats(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription)
        {
            var references = _gameManager.References;
            statController.Dispose();
            var avatar = references.Avatars[mercenaryDescription.AvatarId];
            var statViewDescriptions = _gameManager.References.NewMercenariesDescription.StatViewDescriptions;
            if (avatar == null || statViewDescriptions == null)
            {
                return;
            }
            foreach (var stat in mercenaryDescription.Stats)
            {
                if (!avatar.Stats.ContainsKey(stat.Key))
                {
                    continue;
                }
                if (!statViewDescriptions.TryGetValue(stat.Key, out var statViewDescription))
                {
                    continue;
                }
                double value = avatar.Stats[stat.Key].Generate(_gameManager.Player, _gameManager.EntityContext.Arguments);
                statController.SetStat(statViewDescription, value);
                if (statController.StatsCount >= 4)
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x52b8934
        public void Clear()
        {
            statController.Dispose();
        }

        // PORTED_RVA: 0x52ba44c
        public void Dispose()
        {
            statController.Dispose();
        }

        public MercenaryShortStatController() { }
    }
}
