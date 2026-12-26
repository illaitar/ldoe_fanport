// PORTED_CLASS: PreprocessMapJob
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::Unity.Burst.BurstCompile]
public struct PreprocessMapJob : global::Unity.Jobs.IJob
{
    [global::Unity.Collections.ReadOnly]
    public global::Unity.Collections.NativeArray<sbyte> Heightmap;
    [global::Unity.Collections.ReadOnly]
    public int SizeX;
    [global::Unity.Collections.ReadOnly]
    public int SizeY;
    [global::Unity.Collections.ReadOnly]
    public int NoiseFilterSize;
    [global::Unity.Collections.ReadOnly]
    public bool OnlyPositiveHeights;
    public global::Unity.Collections.NativeArray<bool> Result;

    // PORTED_RVA: 0x44b66dc
    public void Execute()
    {
        int total = SizeX * SizeY;
        var temp = new global::Unity.Collections.NativeArray<bool>(total, global::Unity.Collections.Allocator.Temp, global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
        var visited = new global::Unity.Collections.NativeArray<bool>(total, global::Unity.Collections.Allocator.Temp);

        for (int i = 0; i < total; i++)
        {
            temp[i] = OnlyPositiveHeights ? Heightmap[i] > 0 : Heightmap[i] != 0;
        }

        if (NoiseFilterSize > 0)
        {
            var stack = new global::Unity.Collections.NativeList<int>(total, global::Unity.Collections.Allocator.Temp);
            var region = new global::Unity.Collections.NativeList<int>(total, global::Unity.Collections.Allocator.Temp);
            global::System.Span<int> dx = stackalloc int[4] { 0, 0, 1, -1 };
            global::System.Span<int> dy = stackalloc int[4] { 1, -1, 0, 0 };

            for (int i = 0; i < total; i++)
            {
                if (visited[i])
                {
                    continue;
                }

                bool target = temp[i];
                region.Clear();
                stack.Clear();
                stack.Add(i);
                int count = 0;
                visited[i] = true;

                while (stack.Length > 0)
                {
                    int idx = stack[stack.Length - 1];
                    stack.RemoveAt(stack.Length - 1);
                    count++;
                    region.Add(idx);

                    int y = idx / SizeX;
                    int x = idx - y * SizeX;
                    for (int d = 0; d < 4; d++)
                    {
                        int nx = x + dx[d];
                        int ny = y + dy[d];
                        if (nx >= 0 && ny >= 0 && nx < SizeX && ny < SizeY)
                        {
                            int nIdx = nx + SizeX * ny;
                            if (!visited[nIdx] && temp[nIdx] == target)
                            {
                                visited[nIdx] = true;
                                stack.Add(nIdx);
                            }
                        }
                    }
                }

                if (count <= NoiseFilterSize)
                {
                    for (int j = 0; j < region.Length; j++)
                    {
                        temp[region[j]] = !target;
                    }
                }
            }

            stack.Dispose();
            region.Dispose();
        }

        Result.CopyFrom(temp);
        temp.Dispose();
        visited.Dispose();
    }
}
