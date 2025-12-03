using UnityEngine;

public class GridModeController : MonoBehaviour
{
    public static GridCellBehavior.CellType currentMode = GridCellBehavior.CellType.Free;

    public void SetFree()     { currentMode = GridCellBehavior.CellType.Free; }
    public void SetStart()    { currentMode = GridCellBehavior.CellType.Start; }
    public void SetPick()     { currentMode = GridCellBehavior.CellType.Pick; }
    public void SetGoal()     { currentMode = GridCellBehavior.CellType.Goal; }
    public void SetObstacle() { currentMode = GridCellBehavior.CellType.Obstacle; }
}
