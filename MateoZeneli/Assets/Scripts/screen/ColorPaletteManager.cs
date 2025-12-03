using UnityEngine;

public enum CellPaintMode
{
    None,
    Prohibited,
    Box,
    Target,
    Robot,
    Erase
}

public class ColorPaletteManager : MonoBehaviour
{
    public static ColorPaletteManager Instance;

    public Color prohibitedColor = Color.red;
    public Color boxColor = Color.green;
    public Color targetColor = Color.yellow;
    public Color robotColor = Color.blue;
    public Color eraseColor = Color.white;

    public CellPaintMode currentMode = CellPaintMode.None;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectProhibited() => currentMode = CellPaintMode.Prohibited;
    public void SelectBox()        => currentMode = CellPaintMode.Box;
    public void SelectTarget()     => currentMode = CellPaintMode.Target;
    public void SelectRobot()      => currentMode = CellPaintMode.Robot;
    public void SelectErase()      => currentMode = CellPaintMode.Erase;
}
