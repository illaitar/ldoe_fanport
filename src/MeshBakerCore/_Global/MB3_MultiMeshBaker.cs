// PORTED_CLASS: MB3_MultiMeshBaker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Text;
using DigitalOpus.MB.Core;
using UnityEngine;

public class MB3_MultiMeshBaker : MB3_MeshBakerCommon
{
    [SerializeField]
    protected MB3_MultiMeshCombiner _meshCombiner = new MB3_MultiMeshCombiner();

    public override MB3_MeshCombiner meshCombiner
    {
        // PORTED_RVA: 0x8cd188c
        get
        {
            return _meshCombiner;
        }
    }

    // PORTED_RVA: 0x8cd1134
    public void PrintTimings()
    {
        double tShowHide = 0.0;
        double tAddDel = 0.0;
        double tCollect = 0.0;
        double tInitFrom = 0.0;
        double tInit = 0.0;
        double tCopyPrev = 0.0;
        double tCopyDGO = 0.0;
        double tApply = 0.0;
        double tApplyShowHide = 0.0;
        double tUpdate = 0.0;
        for (int i = 0; i < _meshCombiner.meshCombiners.Count; i++)
        {
            MB3_MeshCombinerSingle c = _meshCombiner.meshCombiners[i].combinedMesh;
            tShowHide += c.db_showHideGameObjects.Elapsed.TotalSeconds;
            tAddDel += c.db_addDeleteGameObjects.Elapsed.TotalSeconds;
            tCollect += c.db_addDeleteGameObjects_CollectMeshData.Elapsed.TotalSeconds;
            tInitFrom += c.db_addDeleteGameObjects_InitFromMeshCombiner.Elapsed.TotalSeconds;
            tInit += c.db_addDeleteGameObjects_Init.Elapsed.TotalSeconds;
            tCopyPrev += c.db_addDeleteGameObjects_CopyArraysFromPreviousBakeBuffersToNewBuffers.Elapsed.TotalSeconds;
            tCopyDGO += c.db_addDeleteGameObjects_CopyFromDGOMeshToBuffers.Elapsed.TotalSeconds;
            tApply += c.db_apply.Elapsed.TotalSeconds;
            tApplyShowHide += c.db_applyShowHide.Elapsed.TotalSeconds;
            tUpdate += c.db_updateGameObjects.Elapsed.TotalSeconds;
        }
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Timings  " + (_meshCombiner.settings.meshAPI == MB_MeshCombineAPIType.betaNativeArrayAPI ? "  newMeshAPI " : " oldMeshAPI"));
        sb.AppendLine("db_showHideGameObjects\t" + tShowHide);
        sb.AppendLine("db_addDeleteGameObjects\t" + tAddDel);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CollectMeshData\t" + tCollect);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_InitFromMeshCombiner\t" + tInitFrom);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_Init\t" + tInit);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CopyArraysFromPreviousBakeBuffersToNewBuffers\t" + tCopyPrev);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CopyFromDGOMeshToBuffers\t" + tCopyDGO);
        sb.AppendLine("\t\tdb_addDeleteGameObjects_CollectMeshData  tdb_addDeleteGameObjects_CollectMeshData ");
        sb.AppendLine("db_apply\t" + tApply);
        sb.AppendLine("db_applyShowHide\t" + tApplyShowHide);
        sb.AppendLine("db_updateGameObjects\t" + tUpdate);
        Debug.Log(sb.ToString());
    }

    // PORTED_RVA: 0x8cd1894
    public override bool AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource)
    {
        UpgradeToCurrentVersionIfNecessary();
        if (_meshCombiner.resultSceneObject == null)
        {
            _meshCombiner.resultSceneObject = new GameObject("CombinedMesh-" + name);
        }
        meshCombiner.name = name + "-mesh";
        return _meshCombiner.AddDeleteGameObjects(gos, deleteGOs, disableRendererInSource);
    }

    // PORTED_RVA: 0x8cd1a3c
    public override bool AddDeleteGameObjectsByID(GameObject[] gos, int[] deleteGOs, bool disableRendererInSource)
    {
        UpgradeToCurrentVersionIfNecessary();
        if (_meshCombiner.resultSceneObject == null)
        {
            _meshCombiner.resultSceneObject = new GameObject("CombinedMesh-" + name);
        }
        meshCombiner.name = name + "-mesh";
        return _meshCombiner.AddDeleteGameObjectsByID(gos, deleteGOs, disableRendererInSource);
    }

    // PORTED_RVA: 0x8cd1be4
    public void OnDestroy()
    {
        if (_meshCombiner != null)
        {
            _meshCombiner.Dispose();
        }
    }

    // PORTED_RVA: 0x8cd1bf8
    public MB3_MultiMeshBaker()
    {
    }
}
