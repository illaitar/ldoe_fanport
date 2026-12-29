// PORTED_CLASS: UniClipboard
public class UniClipboard
{
    private static IBoard _board;

    private static IBoard board
    {
        // PORTED_RVA: 0x954369c
        get
        {
            if (_board == null)
            {
                _board = UnityEngine.Application.platform == UnityEngine.RuntimePlatform.Android
                    ? (IBoard)new AndroidBoard()
                    : new EditorBoard();
            }
            return _board;
        }
    }

    // PORTED_RVA: 0x95437c0
    public static void SetText(string str)
    {
        board.SetText(str);
    }

    // PORTED_RVA: 0x9543868
    public static string GetText()
    {
        return board.GetText();
    }

    // PORTED_RVA: 0x9543904
    public UniClipboard()
    {
    }
}
