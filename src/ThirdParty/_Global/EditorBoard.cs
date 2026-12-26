// PORTED_CLASS: EditorBoard
using UnityEngine;

internal class EditorBoard : IBoard
{
    // PORTED_RVA: 0x954390c
    public void SetText(string str)
    {
        GUIUtility.systemCopyBuffer = str;
    }

    // PORTED_RVA: 0x9543964
    public string GetText()
    {
        return GUIUtility.systemCopyBuffer;
    }

    // PORTED_RVA: 0x95439b4
    public EditorBoard()
    {
    }
}
