// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.PipeBuildingsInitializer
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.SyncSynchronization;
using Assets.Core.Models.Location;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.PrimitiveBuilder;
using Models.Model.PrimitiveBuilder.BuilderGrid;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class PipeBuildingsInitializer : IPipeBuildingsInitializer, IBuilderBuildingsInitializer
    {
        protected readonly IGradableBuildingDescription _gradableDescription;
        protected readonly string _gridId;
        protected readonly EntityContext _context;
        protected readonly BuildingType _buildingType;
        protected readonly IDictionary<string, object> _guidToBuildingItem;
        protected readonly LocationDescription _locationDescription;
        private List<(PipeModel, BuildingsInitializerAddRule, int)> _cache = new List<(PipeModel, BuildingsInitializerAddRule, int)>();

        // PORTED_RVA: 0x5f30ea8
        public PipesBuildingsInitializerDescription Description { get; }

        // PORTED_RVA: 0x5f30eb0
        public PipeBuildingsInitializer(PipesBuildingsInitializerDescription description, IPipeBuildingsInitializerContext initializerContext)
        {
            Description = description;
            _gridId = initializerContext.GridId;
            _context = initializerContext.Context;
            _buildingType = initializerContext.BuildingType;
            _gradableDescription = _context.References.BuilderSupply[initializerContext.SupplyId];
            _guidToBuildingItem = initializerContext.RawBuildingsCollection;
            _locationDescription = initializerContext.LocationDescription;
        }

        // PORTED_RVA: 0x5f3123c
        public virtual IEnumerable<(PipeModel, BuildingsInitializerAddRule, int)> GetPipes()
        {
            if (_cache.Count == 0)
            {
                _cache = IteratePipes().ToList();
            }
            return _cache;
        }

        // PORTED_RVA: 0x5f312f8
        private IEnumerable<(PipeModel, BuildingsInitializerAddRule, int)> IteratePipes()
        {
            PrimitiveBuilderGridModel grid = _context.SyncModels.UserEntities.UserEntity.PrimitiveBuilderModel.GetGrid(_gridId, _buildingType).Item2;
            int count = _locationDescription.GridSizeZ * _locationDescription.GridSizeX;
            for (int i = 0; i < count; i++)
            {
                string key = string.Format("{0}", i);
                IDictionary<string, object> emptyRaw = EmptyRaw.Default;
                IEither<IValue, IPrimitiveBuilding> buildingEither = grid.GetBuilding(key);
                if (buildingEither.IsLeft)
                {
                    if (Description.CheckPrebuiltFilter(_gradableDescription.Id))
                    {
                        int grade = emptyRaw.GetInt("grade", 0);
                        yield return (new PipeModel(i, _context, _gradableDescription, emptyRaw), BuildingsInitializerAddRule.ExistItem, grade);
                    }
                    else
                    {
                        PipeModel pipe = new PipeModel(i, _context, _gradableDescription, emptyRaw);
                        pipe.SetStatus(PipeStatus.None);
                        yield return (pipe, BuildingsInitializerAddRule.ExistItem, 0);
                    }
                }
                else
                {
                    IPrimitiveBuilding primitiveBuilding = buildingEither.AsRight;
                    IDictionary<string, object> rawNode = _guidToBuildingItem.TryGetNode(key, new Dictionary<string, object>());
                    int oldGrade = rawNode.GetInt("grade", 0);
                    if (rawNode.Count == 0)
                    {
                        SyncSynchronizer.MarkToSynchronize();
                    }
                    rawNode["status"] = 1;
                    rawNode["grade"] = primitiveBuilding.Grade;
                    PipeModel pipe = new PipeModel(i, _context, _gradableDescription, rawNode);
                    yield return (pipe, rawNode.Count == 0 ? BuildingsInitializerAddRule.NewItem : BuildingsInitializerAddRule.ExistItem, oldGrade);
                    if (oldGrade < pipe.GradeIndex)
                    {
                        SyncSynchronizer.MarkToSynchronize();
                        yield return (pipe, BuildingsInitializerAddRule.MissingGrade, oldGrade + 1);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5f313ac
        public void Clear()
        {
            _guidToBuildingItem.Clear();
            _cache.Clear();
        }
    }
}
