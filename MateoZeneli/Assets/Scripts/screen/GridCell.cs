using UnityEngine;
using UnityEngine.UI;

public class GridCell : MonoBehaviour
{
    private Image img;
    public CellPaintMode state = CellPaintMode.None;

    private void Awake()
    {
        img = GetComponent<Image>();
    }

    public void OnCellClicked()
    {
        var palette = ColorPaletteManager.Instance;
        if (palette == null) return;

        switch (palette.currentMode)
        {
            case CellPaintMode.Prohibited:
                state = CellPaintMode.Prohibited;
                img.color = palette.prohibitedColor;
                break;

            case CellPaintMode.Box:
                state = CellPaintMode.Box;
                img.color = palette.boxColor;
                break;

            case CellPaintMode.Target:
                state = CellPaintMode.Target;
                img.color = palette.targetColor;
                break;

            case CellPaintMode.Robot:
                state = CellPaintMode.Robot;
                img.color = palette.robotColor;
                break;

            case CellPaintMode.Erase:
                state = CellPaintMode.None;
                img.color = palette.eraseColor;
                break;

            default:
                break;
        }
    }
}
