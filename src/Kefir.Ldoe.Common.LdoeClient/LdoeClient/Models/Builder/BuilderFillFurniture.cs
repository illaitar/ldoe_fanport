// PORTED_CLASS: LdoeClient.Models.Builder.BuilderFillFurniture
using System;
using Models.Maths;

namespace LdoeClient.Models.Builder
{
    public class BuilderFillFurniture
    {
        private readonly IBuilderGridModel _builderGridModel;
        private readonly IBuilderObjectModel _model;
        private int _index;
        private int _xIteration;
        private int _yIteration;
        private int _dx;
        private int _dy;
        private int _x;
        private int _y;
#pragma warning disable 0414
        private bool _over;
        private int _startX;
        private int _startY;
#pragma warning restore 0414

        // PORTED_RVA: 0x89e86d0
        public Int2 Indexes => new Int2(_x, _y);

        // PORTED_RVA: 0x89e8090
        public BuilderFillFurniture(IBuilderGridModel builderGridModel, IBuilderObjectModel model)
        {
            _builderGridModel = builderGridModel;
            _model = model;
        }

        // PORTED_RVA: 0x89e80d4
        public void Start()
        {
            ClearIterator();
            Int2 pivotCellIndexes = _model.PivotCellIndexes;
            SetPosition(pivotCellIndexes.x, pivotCellIndexes.y);
            Tuple<int, int> tuple = NextSpiralPosition(pivotCellIndexes.x, pivotCellIndexes.y);
            if (tuple != null)
            {
                InitStart(tuple.Item1, tuple.Item2);
            }
            else
            {
                _over = true;
            }
        }

        // PORTED_RVA: 0x89e81e8
        private void SetPosition(int x, int y)
        {
            _x = x;
            _y = y;
        }

        // PORTED_RVA: 0x89e83a0
        private void InitStart(int x, int y)
        {
            _startX = x;
            _startY = y;
            SetPosition(x, y);
        }

        // PORTED_RVA: 0x89e81f0
        private Tuple<int, int> NextSpiralPosition(int startX, int startY)
        {
            BuilderGridValue gridValue = _builderGridModel.LocationGridValue;
            int maxIterations = gridValue.Width * gridValue.Height * 4;
            while (_index < maxIterations)
            {
                int x = _xIteration;
                int y = _yIteration;
                if (x == y || (y < 0 && x == -y) || (y > 0 && y == 1 - x))
                {
                    int dx = _dx;
                    _dx = _dy;
                    _dy = -dx;
                }
                _xIteration += _dx;
                _yIteration += _dy;
                if (CheckBuild(startX + x, startY + y))
                {
                    return new Tuple<int, int>(startX + x, startY + y);
                }
                _index++;
            }
            return null;
        }

        // PORTED_RVA: 0x89e83ac
        private bool CheckBuild(int x, int y)
        {
            if (!_builderGridModel.CheckGridBuildFurniture(_model.FurnitureDescription, x, y, _model.State))
            {
                return false;
            }
            return _builderGridModel.CheckGridBuildBattleCharacter(x, y, _model.StateDescription.Size);
        }

        // PORTED_RVA: 0x89e81d4
        private void ClearIterator()
        {
            _index = 0;
            _xIteration = 0;
            _yIteration = 0;
            _dx = -1;
            _dy = 0;
        }
    }
}
