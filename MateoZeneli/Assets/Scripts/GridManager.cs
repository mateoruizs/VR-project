using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    public int gridSize = 10;
    public float cellSize = 0.4f;

    public GridCellBehavior[,] grid;

    public GridCellBehavior startCell;
    public GridCellBehavior pickCell;
    public GridCellBehavior goalCell;

    public List<GridCellBehavior> allCells = new List<GridCellBehavior>();

    void Awake()
    {
        Instance = this;
        grid = new GridCellBehavior[gridSize, gridSize];
    }

    public void InitializeGrid()
    {
        allCells.Clear();
        startCell = null;
        pickCell = null;
        goalCell = null;
    }

    public void RegisterCell(GridCellBehavior cell, int x, int y)
    {
        cell.gridX = x;
        cell.gridY = y;

        grid[x, y] = cell;
        allCells.Add(cell);
    }

    public void UpdateCellType(GridCellBehavior cell)
    {
        switch (cell.cellType)
        {
            case GridCellBehavior.CellType.Start:
                startCell = cell;
                break;

            case GridCellBehavior.CellType.Pick:
                pickCell = cell;
                break;

            case GridCellBehavior.CellType.Goal:
                goalCell = cell;
                break;
        }
    }

    public void ResetGrid()
    {
        foreach (var c in allCells)
            c.SetType(GridCellBehavior.CellType.Free);

        startCell = null;
        pickCell = null;
        goalCell = null;
    }

    public void ComputePath()
    {
        if (startCell == null || pickCell == null || goalCell == null)
        {
            Debug.LogError("MANCANO: Start, Pick o Goal!");
            return;
        }

        var path1 = AStarPathfinder.FindPath(grid, startCell, pickCell);
        var path2 = AStarPathfinder.FindPath(grid, pickCell, goalCell);

        if (path1 == null || path2 == null)
        {
            Debug.LogError("NESSUN PERCORSO TROVATO");
            return;
        }

        // pulisci vecchi path
        foreach (var c in allCells)
        {
            if (c.cellType == GridCellBehavior.CellType.Path)
                c.SetType(GridCellBehavior.CellType.Free);
        }

        // colora percorso
        foreach (var c in path1)
            c.SetType(GridCellBehavior.CellType.Path);

        foreach (var c in path2)
            c.SetType(GridCellBehavior.CellType.Path);

        Debug.Log("PERCORSO VISUALIZZATO");
    }
}
