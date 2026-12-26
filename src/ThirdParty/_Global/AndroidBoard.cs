// PORTED_CLASS: AndroidBoard
using UnityEngine;

internal class AndroidBoard : IBoard
{
    private AndroidJavaClass cb;

    // PORTED_RVA: 0x9543734
    public AndroidBoard()
    {
        cb = new AndroidJavaClass("jp.ne.donuts.uniclipboard.Clipboard");
    }

    // PORTED_RVA: 0x95439bc
    public void SetText(string str)
    {
        Debug.Log("Set Text At AndroidBoard: " + str);
        cb.CallStatic("setText", str);
    }

    // PORTED_RVA: 0x9543ae8
    public string GetText()
    {
        return cb.CallStatic<string>("getText");
    }
}
