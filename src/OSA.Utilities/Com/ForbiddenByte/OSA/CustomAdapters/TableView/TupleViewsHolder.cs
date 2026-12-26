// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.TupleViewsHolder
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple;
using frame8.Logic.Misc.Other.Extensions;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public class TupleViewsHolder : BaseItemViewsHolder
    {
        protected Text _IndexText;

        public ITupleAdapter Adapter { get; private set; }

        // PORTED_RVA: 0x90453cc
        public override void CollectViews()
        {
            base.CollectViews();

            Adapter = root.GetComponent(typeof(ITupleAdapter)) as ITupleAdapter;
            root.GetComponentAtPath("IndexText", out _IndexText);
        }

        // PORTED_RVA: 0x90454c8
        public virtual void UpdateViews(ITuple tuple, ITableColumns columns)
        {
            if (_IndexText)
                _IndexText.text = ItemIndex.ToString();

            Adapter.ResetWithTuple(tuple, columns);
        }

        // PORTED_RVA: 0x904560c
        public TupleViewsHolder()
        {
        }
    }
}
