// PORTED_CLASS: Models.Converter.TableConverterDescription
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.DescriptionReader;

namespace Models.Converter
{
    public class TableConverterDescription : ConverterDescription
    {
        private readonly IList<Tuple<long, long>> _table = new List<Tuple<long, long>>();

        // PORTED_RVA: 0x8c47d38
        public TableConverterDescription(IDescriptionReader reader)
            : base(reader)
        {
            IList<IDescriptionReader> list = reader.GetNode("table").AsNodeList();
            for (int i = 0; i < list.Count; i++)
            {
                IList<long> row = list[i].AsLongList();
                _table.Add(new Tuple<long, long>(row[0], row[1]));
            }
        }

        // PORTED_RVA: 0x8c481e8
        public override long Convert(long amount)
        {
            long prevKey = 0;
            long prevVal = 0;
            long curKey = _table[0].Item1;
            long curVal = _table[0].Item2;
            for (int i = 1; i < _table.Count; i++)
            {
                prevKey = curKey;
                prevVal = curVal;
                Tuple<long, long> entry = _table[i];
                curKey = entry.Item1;
                curVal = entry.Item2;
                if (amount < curKey)
                {
                    break;
                }
            }
            return (long)Math.Floor((double)(curVal - prevVal) / (double)(curKey - prevKey) * (double)(amount - prevKey)) + prevVal;
        }
    }
}
