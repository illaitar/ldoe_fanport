// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.BuilderPipesLocationComponent
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Builder.BuilderInitializers;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Users;
using Client.Models.Builder;
using Extensions;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class BuilderPipesLocationComponent : LocationComponentBase<BuilderPlumbingLocationComponentDescription>
    {
        private readonly IList<PipeModel> _pipes;
        private readonly HashSet<PipeModel> _existPipes = new HashSet<PipeModel>();
        private readonly Dictionary<int, PipesChain> _pipesChains;

        // PORTED_RVA: 0x5d2ffec
        // PORTED_RVA: 0x5d30088
        public event PipeStatusChanged StatusChanged;

        // PORTED_RVA: 0x5d30124
        // PORTED_RVA: 0x5d301c0
        public event Action ChainChanged;

        // PORTED_RVA: 0x5d3025c
        public int Count => _pipes != null ? _pipes.Count : 0;

        // PORTED_RVA: 0x5d30308
        public IEnumerable<int> ExistIndexes => _existPipes.Select(p => p.Index);

        // PORTED_RVA: 0x5d30404
        public IEnumerable<PipesChain> ExistChains => _pipesChains.Values;

        // PORTED_RVA: 0x5d30454
        public BuilderPipesLocationComponent(BuilderPlumbingLocationComponentDescription description, LocationModel location, IDictionary<string, object> initNode)
            : base(description, location, initNode)
        {
            _pipes = new List<PipeModel>(Location.Description.GridSizeX * Location.Description.GridSizeZ);
            _pipesChains = new Dictionary<int, PipesChain>();
            IDictionary<string, object> rawNodes = initNode.TryGetNode("pipe_nodes");
            BuildingType buildingType = BuilderHelper.GetBuildingTypeByStringType(Description.BuildingType);
            PipeBuildingsInitializerContext initializerContext = new PipeBuildingsInitializerContext(
                location.Description.Builder.Id,
                location.Context,
                buildingType,
                rawNodes,
                Description.SupplyId,
                location.Description);
            IPipeBuildingsInitializer initializer = (IPipeBuildingsInitializer)location.Description.Builder.BuildingsInitializers[buildingType].BuildInitializer(initializerContext);
            FillExistPipes(initializer);
            ProcessNewPipes(initializer);
            FillExistedPipes();
            InitPipesChains();
            initializer.Clear();
        }

        // PORTED_RVA: 0x5d311b0
        public override void InitFromDescription()
        {
            base.InitFromDescription();
            foreach (PipeLocationDescription prebuildPipe in Description.PrebuildPipes)
            {
                int index = prebuildPipe.Position.Item1 + Location.Description.GridSizeX * prebuildPipe.Position.Item2;
                BuildPipe(index, prebuildPipe.GradeIndex, true);
            }
        }

        // PORTED_RVA: 0x5d3117c
        private void InitPipesChains()
        {
            FillChainsForPipes(_existPipes);
            ChainChanged?.Invoke();
        }

        // PORTED_RVA: 0x5d31844
        private void FillChainsForPipes(IEnumerable<PipeModel> pipes)
        {
            foreach (PipeModel pipe in pipes)
            {
                PipesChain chain = GetChainForPipeIndex(pipe.Index);
                if (!chain.Pipes.Contains(pipe))
                {
                    pipe.FillPipesChain(chain);
                }
                if (chain.Count != 0)
                {
                    foreach (PipeModel chainPipe in chain.Pipes)
                    {
                        _pipesChains[chainPipe.Index] = chain;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d32048
        private void ClearChainsForPipes(PipesChain chain)
        {
            foreach (PipeModel pipe in chain.Pipes)
            {
                _pipesChains.Remove(pipe.Index);
            }
        }

        // PORTED_RVA: 0x5d30870
        private void FillExistPipes(IPipeBuildingsInitializer pipesInitializer)
        {
            foreach ((PipeModel pipe, _, _) in pipesInitializer.GetPipes())
            {
                pipe.StatusChanged += OnPipeStatusChanged;
                _pipes.Add(pipe);
            }
        }

        // PORTED_RVA: 0x5d30c6c
        private void ProcessNewPipes(IPipeBuildingsInitializer pipesInitializer)
        {
            foreach ((PipeModel pipe, BuildingsInitializerAddRule rule, int startGrade) in pipesInitializer.GetPipes())
            {
                if (rule == BuildingsInitializerAddRule.NewItem)
                {
                    AwardMissingGrades(pipe, 0, pipe.GradeIndex - 1);
                    BuildPipe(pipe.Index, pipe.GradeIndex, true);
                }
                else if (rule == BuildingsInitializerAddRule.MissingGrade)
                {
                    AwardMissingGrades(pipe, startGrade, pipe.GradeIndex);
                }
            }
        }

        // PORTED_RVA: 0x5d323d0
        private void AwardMissingGrades(IGradableBuilding building, int startGradeIndex, int endGradeIndex)
        {
            for (int i = startGradeIndex; i <= endGradeIndex; i++)
            {
                building.GradableBuildingDescription.Grades[i].BuildReward.Award(EntityContext.Player);
            }
        }

        // PORTED_RVA: 0x5d326bc
        private void OnPipeStatusChanged(int cellindex, PipeStatus oldStatus, PipeStatus newStatus)
        {
            if (oldStatus == newStatus)
            {
                return;
            }

            PipeModel pipe = _pipes[cellindex];
            if (newStatus == PipeStatus.Exist)
            {
                _existPipes.Add(pipe);
                AddNeighbours(pipe);
            }
            else if (oldStatus == PipeStatus.Exist)
            {
                if (newStatus != PipeStatus.Broken)
                {
                    if (newStatus != PipeStatus.None)
                    {
                        goto invokeChanged;
                    }
                    _existPipes.Remove(pipe);
                }
                RemoveNeighbours(pipe);
            }

            UpdatePipeChains(pipe, pipe.Status);

        invokeChanged:
            StatusChanged?.Invoke(cellindex, oldStatus, newStatus);
        }

        // PORTED_RVA: 0x5d30ff0
        private void FillExistedPipes()
        {
            for (int i = 0; i < _pipes.Count; i++)
            {
                PipeModel pipe = _pipes[i];
                if (pipe.Status == PipeStatus.Exist)
                {
                    _existPipes.Add(pipe);
                    AddNeighbours(pipe);
                }
            }
        }

        // PORTED_RVA: 0x5d32e60
        private void RemoveNeighbours(PipeModel pipeModel)
        {
            List<PipeModel> list = new List<PipeModel>(pipeModel.GetNeighbours());
            foreach (PipeModel neighbour in list)
            {
                pipeModel.RemoveNeighbour(neighbour);
                neighbour.RemoveNeighbour(pipeModel);
            }
        }

        // PORTED_RVA: 0x5d32860
        private void AddNeighbours(PipeModel pipeModel)
        {
            foreach (int nearCell in LBViewHelper.GetNearCellsEnum(Location.Description, this, pipeModel.Index, PipeStatus.Exist))
            {
                PipeModel neighbour = _pipes[nearCell];
                if (neighbour != pipeModel)
                {
                    pipeModel.AddNeighbour(neighbour);
                    neighbour.AddNeighbour(pipeModel);
                }
            }
        }

        // PORTED_RVA: 0x5d26a9c
        public PipeStatus GetPipeStatus(int index)
        {
            if (index < 0 || _pipes.Count <= index)
            {
                return PipeStatus.None;
            }
            return _pipes[index].Status;
        }

        // PORTED_RVA: 0x5d330b8
        public PipeModel GetPipeModel(int index)
        {
            if (index < 0 || _pipes.Count <= index)
            {
                return null;
            }
            return _pipes[index];
        }

        // PORTED_RVA: 0x5d314cc
        public void BuildPipe(int pipeModelIndex, int grade, bool ignoreBuildPrice = false)
        {
            PipeModel pipeModel = GetPipeModel(pipeModelIndex);
            if (pipeModel == null)
            {
                return;
            }

            pipeModel.SetGrade(grade);
            if (!ignoreBuildPrice)
            {
                pipeModel.CurrentGradeDescription.BuildPrice.Pay(EntityContext.Player, EntityContext.Arguments, 1);
            }
            pipeModel.CurrentGradeDescription.BuildReward.Award(EntityContext.Player, EntityContext.Arguments);
            pipeModel.BuildingCommunications.SetToDefault();
            _pipes[pipeModel.Index].SetStatus(PipeStatus.Exist);
        }

        // PORTED_RVA: 0x5d331f0
        public void ChangePipeStatus(int index, PipeStatus status)
        {
            _pipes[index].SetStatus(status);
        }

        // PORTED_RVA: 0x5d32c18
        private void UpdatePipeChains(PipeModel pipeModel, PipeStatus status)
        {
            if (status == PipeStatus.None)
            {
                PipesChain chain = GetChainForPipeIndex(pipeModel.Index);
                ClearChainsForPipes(chain);
                chain.Remove(pipeModel);
                FillChainsForPipes(chain.Pipes);
            }
            else if (status == PipeStatus.Broken || status == PipeStatus.Exist)
            {
                HashSet<PipeModel> pipes = new HashSet<PipeModel>(pipeModel.GetNeighbours());
                pipes.Add(pipeModel);
                foreach (PipeModel pipe in pipes)
                {
                    ClearChainsForPipes(GetChainForPipeIndex(pipe.Index));
                }
                FillChainsForPipes(pipes);
            }
            ChainChanged?.Invoke();
        }

        // PORTED_RVA: 0x5d31e08
        private PipesChain GetChainForPipe(PipeModel pipe)
        {
            return GetChainForPipeIndex(pipe.Index);
        }

        // PORTED_RVA: 0x5d333a8
        private PipesChain GetChainForPipeIndex(int index)
        {
            if (!_pipesChains.TryGetValue(index, out PipesChain chain))
            {
                chain = new PipesChain(Description.SupplyId);
            }
            return chain;
        }

        // PORTED_RVA: 0x5d31dec
        private void CallChainChanged()
        {
            ChainChanged?.Invoke();
        }

        // PORTED_RVA: 0x5d33564
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("pipe_nodes");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (PipeModel pipe in _existPipes)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(string.Format("{0}", pipe.Index), pipe);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
