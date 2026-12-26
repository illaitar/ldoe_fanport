using System.Collections.Generic;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads.Grid
{
    public struct GridElement
    {
        public Vector3 Position;
        public Trace[] Traces;
        public int LastIndex;
        public byte BusyChannels;
        private static readonly GridElement emptyElement;

        public static GridElement Empty => emptyElement;

        public GridElement(Vector3 position, int maxTraceCount)
        {
            Position = position;
            Traces = new Trace[maxTraceCount];
            BusyChannels = 0;
            LastIndex = -1;
        }

        public void AddTrace(int traceId, byte mask)
        {
            UpdateTrace(traceId, mask);
        }

        public void RemoveTrace(int id)
        {
            DeleteTrace(id);
        }

        public void RemoveAllTraces()
        {
            LastIndex = -1;
            RecalculateChannelMask();
        }

        public bool ContainsTrace(int traceId)
        {
            for (int i = 0; i <= LastIndex; i++)
            {
                if (Traces[i].Id == traceId)
                {
                    return true;
                }
            }
            return false;
        }

        public bool ContainsAnyTrace(HashSet<int> traces)
        {
            for (int i = 0; i <= LastIndex; i++)
            {
                if (traces.Contains(Traces[i].Id))
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsChannelsBusy(byte mask)
        {
            return (BusyChannels & mask) != 0;
        }

        private void UpdateTrace(int traceId, byte mask)
        {
            for (int i = 0; i <= LastIndex; i++)
            {
                if (Traces[i].Id == traceId)
                {
                    Traces[i].Count++;
                    return;
                }
            }
            LastIndex = (LastIndex + 1) % Traces.Length;
            Traces[LastIndex] = new Trace
            {
                Id = traceId,
                Mask = mask,
                Count = 1
            };
            BusyChannels |= mask;
        }

        private void DeleteTrace(int id)
        {
            for (int i = 0; i <= LastIndex; i++)
            {
                if (Traces[i].Id == id)
                {
                    if (Traces[i].Count > 1)
                    {
                        Traces[i].Count--;
                        return;
                    }
                    for (int j = i; j < LastIndex; j++)
                    {
                        Traces[j] = Traces[j + 1];
                    }
                    LastIndex--;
                    RecalculateChannelMask();
                    return;
                }
            }
        }

        private void RecalculateChannelMask()
        {
            BusyChannels = 0;
            for (int i = 0; i <= LastIndex; i++)
            {
                BusyChannels |= Traces[i].Mask;
            }
        }
    }
}
