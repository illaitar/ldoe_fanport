// PORTED_CLASS: Models.BuilderWallsRules.BuilderWallsRules
using System;
using System.Collections.Generic;
using System.Linq;
using Models.Model.BuilderSettings;

namespace Models.BuilderWallsRules
{
    public class BuilderWallsRules : IBuilderWallsRules
    {
        private readonly IBuilderSettingsDescription _builderSettings;

        // PORTED_RVA: 0x8c48508
        public BuilderWallsRules(IBuilderSettingsDescription builderSettings)
        {
            if (builderSettings == null)
            {
                throw new ArgumentException("wrong builderSettings argument");
            }
            _builderSettings = builderSettings;
        }

        // PORTED_RVA: 0x8c48584
        public int GetWallIndex(int x, int y, int localWallIndex)
        {
            return localWallIndex + (x + _builderSettings.Size.x * y) * 4;
        }

        // PORTED_RVA: 0x8c48648
        public IEnumerable<int> GetWallsIndexes(int x, int y, int sizeX, int sizeY, int localWallIndex)
        {
            return GetSideCells(x, y, sizeX, sizeY, localWallIndex).Select(cell => GetWallIndex(cell.Item1, cell.Item2, localWallIndex));
        }

        // PORTED_RVA: 0x8c4877c
        private IEnumerable<ValueTuple<int, int>> GetSideCells(int x, int y, int sizeX, int sizeY, int localWallIndex)
        {
            switch (localWallIndex)
            {
                case 0:
                    return GetLeftSideCells(x, y, sizeY);
                case 1:
                    return GetRightSideCells(x, y, sizeX, sizeY);
                case 2:
                    return GetBottomSideCells(x, y, sizeX);
                case 3:
                    return GetTopSideCells(x, y, sizeX, sizeY);
                default:
                    throw new NotSupportedException("wrong side");
            }
        }

        // PORTED_RVA: 0x8c48800
        private IEnumerable<ValueTuple<int, int>> GetLeftSideCells(int x, int y, int sizeY)
        {
            for (int cy = y; cy < y + sizeY; cy++)
            {
                yield return new ValueTuple<int, int>(x, cy);
            }
        }

        // PORTED_RVA: 0x8c48888
        private IEnumerable<ValueTuple<int, int>> GetRightSideCells(int x, int y, int sizeX, int sizeY)
        {
            int rx = x + sizeX - 1;
            for (int cy = y; cy < y + sizeY; cy++)
            {
                yield return new ValueTuple<int, int>(rx, cy);
            }
        }

        // PORTED_RVA: 0x8c48920
        private IEnumerable<ValueTuple<int, int>> GetBottomSideCells(int x, int y, int sizeX)
        {
            for (int cx = x; cx < x + sizeX; cx++)
            {
                yield return new ValueTuple<int, int>(cx, y);
            }
        }

        // PORTED_RVA: 0x8c489a8
        private IEnumerable<ValueTuple<int, int>> GetTopSideCells(int x, int y, int sizeX, int sizeY)
        {
            int ty = y + sizeY - 1;
            for (int cx = x; cx < x + sizeX; cx++)
            {
                yield return new ValueTuple<int, int>(cx, ty);
            }
        }
    }
}
