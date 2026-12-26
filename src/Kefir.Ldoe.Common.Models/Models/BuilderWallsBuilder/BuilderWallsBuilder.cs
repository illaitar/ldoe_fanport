// PORTED_CLASS: Models.BuilderWallsBuilder.BuilderWallsBuilder
using System;
using System.Collections.Generic;
using Models.BuilderWalls;
using Models.BuilderWallsRules;
using Models.Model.BuilderGradeDescription;

namespace Models.BuilderWallsBuilder
{
    public class BuilderWallsBuilder : IBuilderWallsBuilder
    {
        private IDictionary<int, byte> _wallsSettings;
        private IBuilderWalls _builderWalls;

        // PORTED_RVA: 0x8c49a20
        public BuilderWallsBuilder()
        {
        }

        // PORTED_RVA: 0x8c49398
        public void InitializeWallsSettings(IBuilderWallsRules rules, IBuilderGradeDescription grade)
        {
            _wallsSettings = new Dictionary<int, byte>();
            foreach (ValueTuple<int, int, byte, byte> wall in grade.BuilderWalls)
            {
                int wallIndex = rules.GetWallIndex(wall.Item1, wall.Item2, wall.Item3);
                _wallsSettings.Add(wallIndex, wall.Item4);
            }
        }

        // PORTED_RVA: 0x8c49828
        public void Build(IBuilderWallsRules rules)
        {
            _builderWalls = new BuilderWalls.BuilderWalls(rules, _wallsSettings);
        }

        // PORTED_RVA: 0x8c49a18
        public IBuilderWalls GetResult()
        {
            return _builderWalls;
        }
    }
}
