// PORTED_CLASS: Location.GeneratorController.GeneratorParameters
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;

namespace Location.GeneratorController
{
    public readonly struct GeneratorParameters
    {
        public readonly LocationStructureDescription Description;
        public readonly IEntityContext Context;
        public readonly LocationStructureSettingsDescription SettingsDescription;
        public readonly IReadOnlyDictionary<string, MajorMinorPointOfInterestDescription> PoiDescriptions;
        public readonly IReadOnlyDictionary<string, UltraMinorPointOfInterestDescription> MicroPoiDescriptions;
        public readonly string SeasonId;
        public readonly SandboxTerrainPreviewMode SandboxPreviewMode;
        public readonly BundleLoader BundleLoader;

        // PORTED_RVA: 0x5450e8c
        public GeneratorParameters(IEntityContext context, LocationStructureDescription description, LocationStructureSettingsDescription settingsDescription, IReadOnlyDictionary<string, MajorMinorPointOfInterestDescription> poiDescriptions, IReadOnlyDictionary<string, UltraMinorPointOfInterestDescription> microPoiDescriptions, string seasonId, SandboxTerrainPreviewMode sandboxPreviewMode, BundleLoader bundleLoader)
        {
            Context = context;
            Description = description;
            SettingsDescription = settingsDescription;
            PoiDescriptions = poiDescriptions;
            MicroPoiDescriptions = microPoiDescriptions;
            SeasonId = seasonId;
            SandboxPreviewMode = sandboxPreviewMode;
            BundleLoader = bundleLoader;
        }
    }
}
