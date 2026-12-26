using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.PcSettings.Descriptions;
using UnityEngine;
using Utils;

namespace Assets.Core.Manager
{
    public sealed class GraphicsQualityController
    {
        private const string QualityKey = "quality";

        public Selection<GraphicsQuality> QualityChanged { get; } = new Selection<GraphicsQuality>();

        public void Initialize()
        {
            QualityChanged.Selected -= OnQualityChanged;
            QualityChanged.Selected += OnQualityChanged;
            int level = LdoePlayerPrefs.GetInt(QualityKey, SystemRequirementHelper.GetAutoQualityLevel());
            QualityChanged.Item = ToGraphicsQuality(level);
        }

        public void ApplyDefault(DefaultGraphicsQualitySettings settings)
        {
            if (LdoePlayerPrefs.HasKey(QualityKey))
            {
                return;
            }
            if (!settings.IsConfigured)
            {
                return;
            }
            int level = settings.SelectLevel(
                SystemInfo.graphicsDeviceName,
                SystemInfo.systemMemorySize,
                SystemInfo.deviceModel,
                SystemInfo.processorType);
            QualityChanged.Item = ToGraphicsQuality(level);
        }

        public void SetQuality(GraphicsQuality quality)
        {
            LdoePlayerPrefs.SetInt(QualityKey, quality.Level);
            LdoePlayerPrefs.Save();
            QualityChanged.Item = quality;
        }

        private static GraphicsQuality ToGraphicsQuality(int level)
        {
            switch (level)
            {
                case -1:
                    return GraphicsQuality.UltraLow;
                case 0:
                    return GraphicsQuality.Low;
                case 1:
                    return GraphicsQuality.High;
                default:
                    return GraphicsQuality.Ultra;
            }
        }

        private static void OnQualityChanged(Selection<GraphicsQuality> self, GraphicsQuality oldItem, GraphicsQuality newItem)
        {
            QualitySettings.SetQualityLevel(newItem.Level + 1, true);
        }

        public GraphicsQualityController()
        {
        }
    }
}
