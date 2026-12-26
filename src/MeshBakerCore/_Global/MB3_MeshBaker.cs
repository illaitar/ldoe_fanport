#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Text;
using DigitalOpus.MB.Core;
using UnityEngine;

public class MB3_MeshBaker : MB3_MeshBakerCommon
{
    [SerializeField]
    protected MB3_MeshCombinerSingle _meshCombiner = new MB3_MeshCombinerSingle();

    // PORTED_RVA: 0x8ccd2fc
    public override MB3_MeshCombiner meshCombiner
    {
        get => _meshCombiner;
    }

    // PORTED_RVA: 0x8cccb18
    public void PrintTimings()
    {
        MB3_MeshCombinerSingle c = _meshCombiner;
        double tShowHide = 0.0 + c.db_showHideGameObjects.Elapsed.TotalSeconds;
        double tAddDel = 0.0 + c.db_addDeleteGameObjects.Elapsed.TotalSeconds;
        double tCollect = 0.0 + c.db_addDeleteGameObjects_CollectMeshData.Elapsed.TotalSeconds;
        double tCollectA = 0.0 + c.db_addDeleteGameObjects_CollectMeshData_a.Elapsed.TotalSeconds;
        double tCollectB = 0.0 + c.db_addDeleteGameObjects_CollectMeshData_b.Elapsed.TotalSeconds;
        double tCollectC = 0.0 + c.db_addDeleteGameObjects_CollectMeshData_c.Elapsed.TotalSeconds;
        double tInitFrom = 0.0 + c.db_addDeleteGameObjects_InitFromMeshCombiner.Elapsed.TotalSeconds;
        double tInit = 0.0 + c.db_addDeleteGameObjects_Init.Elapsed.TotalSeconds;
        double tCopyPrev = 0.0 + c.db_addDeleteGameObjects_CopyArraysFromPreviousBakeBuffersToNewBuffers.Elapsed.TotalSeconds;
        double tCopyDgo = 0.0 + c.db_addDeleteGameObjects_CopyFromDGOMeshToBuffers.Elapsed.TotalSeconds;
        double tApply = 0.0 + c.db_apply.Elapsed.TotalSeconds;
        double tApplyShowHide = 0.0 + c.db_applyShowHide.Elapsed.TotalSeconds;
        double tUpdate = 0.0 + c.db_updateGameObjects.Elapsed.TotalSeconds;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Timings  " + (_meshCombiner.settings.meshAPI == MB_MeshCombineAPIType.betaNativeArrayAPI ? "  newMeshAPI " : " oldMeshAPI"));
        sb.AppendLine("db_showHideGameObjects\t" + tShowHide);
        sb.AppendLine("db_addDeleteGameObjects\t" + tAddDel);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CollectMeshData\t" + tCollect);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CollectMeshDataA\t\t" + tCollectA);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CollectMeshDataB\t\t" + tCollectB);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CollectMeshDataC\t\t" + tCollectC);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_InitFromMeshCombiner\t" + tInitFrom);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_Init\t" + tInit);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CopyArraysFromPreviousBakeBuffersToNewBuffers\t" + tCopyPrev);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CopyFromDGOMeshToBuffers\t" + tCopyDgo);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CollectMeshData  tdb_addDeleteGameObjects_CollectMeshData ");
        sb.AppendLine("db_apply\t" + tApply);
        sb.AppendLine("db_applyShowHide\t" + tApplyShowHide);
        sb.AppendLine("db_updateGameObjects\t" + tUpdate);
        Debug.Log(sb.ToString());
    }

    // PORTED_RVA: 0x8ccd304
    public void BuildSceneMeshObject()
    {
        _meshCombiner.BuildSceneMeshObject();
    }

    // PORTED_RVA: 0x8ccd324
    public virtual void ApplyShowHide()
    {
        _meshCombiner.ApplyShowHide();
    }

    // PORTED_RVA: 0x8ccd344
    public override bool AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource)
    {
        UpgradeToCurrentVersionIfNecessary();
        _meshCombiner.name = name + "-mesh";
        return _meshCombiner.AddDeleteGameObjects(gos, deleteGOs, disableRendererInSource);
    }

    // PORTED_RVA: 0x8ccd454
    public override bool AddDeleteGameObjectsByID(GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource)
    {
        UpgradeToCurrentVersionIfNecessary();
        _meshCombiner.name = name + "-mesh";
        return _meshCombiner.AddDeleteGameObjectsByID(gos, deleteGOinstanceIDs, disableRendererInSource);
    }

    // PORTED_RVA: 0x8ccd50c
    public void OnDestroy()
    {
        if (meshCombiner != null)
        {
            meshCombiner.Dispose();
        }
    }

    // PORTED_RVA: 0x8ccd550
    public MB3_MeshBaker()
    {
    }
}
