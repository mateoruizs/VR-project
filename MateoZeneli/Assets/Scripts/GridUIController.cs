using UnityEngine;

public class GridUIController : MonoBehaviour
{
    public void ResetGrid()
    {
        GridManager.Instance.ResetGrid();
    }

    public void ComputePath()
    {
        GridManager.Instance.ComputePath();
    }
}
