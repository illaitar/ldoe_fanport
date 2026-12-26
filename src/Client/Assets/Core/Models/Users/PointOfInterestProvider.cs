// PORTED_CLASS: Assets.Core.Models.Users.PointOfInterestProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Location;

namespace Assets.Core.Models.Users
{
    public sealed class PointOfInterestProvider
    {
        public sealed class Config
        {
            // PORTED_RVA: 0x5fa3d1c
            // PORTED_RVA: 0x5fa3d24
            public IReadOnlyList<MajorMinorPointOfInterestModel.Data> DefaultMajorMinorPointsOfInterests { get; set; }

            // PORTED_RVA: 0x5fa3d2c
            // PORTED_RVA: 0x5fa3d34
            public IReadOnlyList<UltraMinorPointOfInterestModel.Data> DefaultUltraMinorPointsOfInterests { get; set; }

            // PORTED_RVA: 0x5fa3d3c
            // PORTED_RVA: 0x5fa3d44
            public Func<string, MajorMinorPointOfInterestDescription> MajorMinorPointOfInterestGetter { get; set; }

            // PORTED_RVA: 0x5fa3d4c
            // PORTED_RVA: 0x5fa3d54
            public Func<string, UltraMinorPointOfInterestDescription> UltraMinorPointOfInterestGetter { get; set; }

            // PORTED_RVA: 0x5fa3d5c
            // PORTED_RVA: 0x5fa3d64
            public Func<string, LocationSpawnScenario> SpawnScenarioGetter { get; set; }

            // PORTED_RVA: 0x5fa3d6c
            // PORTED_RVA: 0x5fa3d74
            public Func<MajorMinorPointOfInterestModel.Data, IEnumerable<LocationSpawnScenarioRule>> SpawnRulesGetter { get; set; }

            // PORTED_RVA: 0x5fa3d7c
            // PORTED_RVA: 0x5fa3d84
            public SandboxTerrainPreviewMode SandboxTerrainPreviewMode { get; set; }

            // PORTED_RVA: 0x5fa3d8c
            private static PointOfInterestSpawnScenariosDescription Description => GameManager.Instance.References.PointOfInterestSpawnScenarios;

            // PORTED_RVA: 0x5fa3afc
            public void Set(Config other)
            {
                DefaultMajorMinorPointsOfInterests = other.DefaultMajorMinorPointsOfInterests;
                DefaultUltraMinorPointsOfInterests = other.DefaultUltraMinorPointsOfInterests;
                MajorMinorPointOfInterestGetter = other.MajorMinorPointOfInterestGetter;
                UltraMinorPointOfInterestGetter = other.UltraMinorPointOfInterestGetter;
                SpawnScenarioGetter = other.SpawnScenarioGetter;
                SpawnRulesGetter = other.SpawnRulesGetter;
                SandboxTerrainPreviewMode = other.SandboxTerrainPreviewMode;
            }

            // PORTED_RVA: 0x5fa300c
            public Config()
            {
                DefaultMajorMinorPointsOfInterests = Array.Empty<MajorMinorPointOfInterestModel.Data>();
                DefaultUltraMinorPointsOfInterests = Array.Empty<UltraMinorPointOfInterestModel.Data>();
                MajorMinorPointOfInterestGetter = pointOfInterestId => Description.MajorMinorPointsOfInterests[pointOfInterestId];
                UltraMinorPointOfInterestGetter = pointOfInterestId => Description.UltraMinorPointsOfInterests[pointOfInterestId];
                SpawnScenarioGetter = spawnScenarioId => GameManager.Instance.References.LocationSpawnScenarios[spawnScenarioId];
                SpawnRulesGetter = pointOfInterest => pointOfInterest.Description.LocationScenarioSpawnRules;
            }
        }

        private readonly EntityContext _context;
        private readonly LocationGeneratorMediator _locationGeneratorMediator;
        private readonly Config _mainConfig;
        private CharacterModel _subscribedCharacter;

        // PORTED_RVA: 0x5fa3004
        public Config SandboxConfig { get; }

        // PORTED_RVA: 0x5f989b8
        public PointOfInterestProvider(EntityContext context, LocationGeneratorMediator locationGeneratorMediator)
        {
            SandboxConfig = new Config();
            _mainConfig = new Config();
            _context = context;
            _locationGeneratorMediator = locationGeneratorMediator;
            context.Player.GlobalMapMovement.MoveStarted += OnMoveStarted;
            context.Player.GlobalMapMovement.LeftLocation += OnLeftLocation;
            context.Player.OnCharacterUpdated += OnPlayerCharacterUpdated;
            SubscribeToCharacterDeath(context.Player.Character);
        }

        // PORTED_RVA: 0x5fa3454
        public IEnumerable<ValueTuple<LocationSpawnScenario, MajorMinorPointOfInterestModel.Data>> GeneratePointsOfInterests(LocationModel location, IArguments arguments, out IReadOnlyList<UltraMinorPointOfInterestModel.Data> resultUltraMinorPointsOfInterests)
        {
            Config config = GetActualConfig(location);
            IReadOnlyList<MajorMinorPointOfInterestModel.Data> majorMinorPointsOfInterests = config.DefaultMajorMinorPointsOfInterests;
            resultUltraMinorPointsOfInterests = config.DefaultUltraMinorPointsOfInterests;
            if (_locationGeneratorMediator.TryGetGeneratedPointsOfInterests(location, out IReadOnlyList<MajorMinorPointOfInterestModel.Data> generatedMajorMinorPointsOfInterests, out IReadOnlyList<UltraMinorPointOfInterestModel.Data> generatedUltraMinorPointsOfInterests))
            {
                majorMinorPointsOfInterests = Combine(majorMinorPointsOfInterests, generatedMajorMinorPointsOfInterests);
                resultUltraMinorPointsOfInterests = Combine(resultUltraMinorPointsOfInterests, generatedUltraMinorPointsOfInterests);
            }
            IEnumerable<ValueTuple<LocationSpawnScenario, MajorMinorPointOfInterestModel.Data>> result = Enumerable.Empty<ValueTuple<LocationSpawnScenario, MajorMinorPointOfInterestModel.Data>>();
            foreach (MajorMinorPointOfInterestModel.Data pointOfInterest in majorMinorPointsOfInterests)
            {
                result = result.Concat(ExtractSpawnScenarios(config, config.SpawnRulesGetter(pointOfInterest), pointOfInterest, arguments));
            }
            return result;
        }

        // PORTED_RVA: 0x679bac8
        private static IReadOnlyList<T> Combine<T>(IReadOnlyList<T> defaults, IReadOnlyList<T> generated)
        {
            if (defaults.Count == 0)
            {
                return generated;
            }
            if (generated.Count == 0)
            {
                return defaults;
            }
            List<T> list = new List<T>(defaults.Count + generated.Count);
            list.AddRange(defaults);
            list.AddRange(generated);
            return list;
        }

        // PORTED_RVA: 0x5fa3910
        private IEnumerable<ValueTuple<LocationSpawnScenario, MajorMinorPointOfInterestModel.Data>> ExtractSpawnScenarios(Config config, IEnumerable<LocationSpawnScenarioRule> scenarioSpawnRules, MajorMinorPointOfInterestModel.Data pointOfInterest, IArguments arguments)
        {
            foreach (string spawnScenarioId in scenarioSpawnRules.GetSpawnScenarioIds(_context.Player, arguments, null))
            {
                yield return (config.SpawnScenarioGetter(spawnScenarioId), pointOfInterest);
            }
        }

        // PORTED_RVA: 0x5fa3a30
        public MajorMinorPointOfInterestDescription GetMajorMinorPointOfInterest(LocationModel location, string pointOfInterestId)
        {
            return GetActualConfig(location).MajorMinorPointOfInterestGetter(pointOfInterestId);
        }

        // PORTED_RVA: 0x5fa3a88
        public UltraMinorPointOfInterestDescription GetUltraMinorPointOfInterest(LocationModel location, string pointOfInterestId)
        {
            return GetActualConfig(location).UltraMinorPointOfInterestGetter(pointOfInterestId);
        }

        // PORTED_RVA: 0x5fa3ae0
        public void ResetSandboxConfig()
        {
            SandboxConfig.Set(_mainConfig);
        }

        // PORTED_RVA: 0x5fa3b84
        public static bool IsSandboxLocation(LocationModel location)
        {
            return IsSandboxLocation(location.Description.Id);
        }

        // PORTED_RVA: 0x5fa3ba4
        public static bool IsSandboxLocation(string locationId)
        {
            if (IsLegacySandboxLocation(locationId))
            {
                return true;
            }
            return locationId == "sandbox_arena";
        }

        // PORTED_RVA: 0x5fa3c0c
        public static bool IsLegacySandboxLocation(string locationId)
        {
            return locationId == "sandbox";
        }

        // PORTED_RVA: 0x5fa38e4
        public Config GetActualConfig(LocationModel location)
        {
            return IsSandboxLocation(location) ? SandboxConfig : _mainConfig;
        }

        // PORTED_RVA: 0x5fa3c58
        private void OnMoveStarted(GlobalMapMovement _, double __)
        {
            _context.Location?.ResetCheckpointPointOfInterest();
        }

        // PORTED_RVA: 0x5fa3c8c
        private void OnLeftLocation()
        {
            _context.Location?.ResetCheckpointPointOfInterest();
        }

        // PORTED_RVA: 0x5fa3cbc
        private void OnPlayerCharacterUpdated()
        {
            SubscribeToCharacterDeath(_context.Player.Character);
        }

        // PORTED_RVA: 0x5fa3354
        private void SubscribeToCharacterDeath(CharacterModel character)
        {
            if (_subscribedCharacter != null)
            {
                _subscribedCharacter.Died -= OnPlayerCharacterDied;
            }
            _subscribedCharacter = character;
            if (_subscribedCharacter != null)
            {
                _subscribedCharacter.Died += OnPlayerCharacterDied;
            }
        }

        // PORTED_RVA: 0x5fa3cec
        private void OnPlayerCharacterDied(CharacterModel character)
        {
            _context.Location?.ResetCheckpointPointOfInterest();
        }
    }
}
