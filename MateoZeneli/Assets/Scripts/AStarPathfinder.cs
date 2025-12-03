using System.Collections.Generic;
using UnityEngine;

public static class AStarPathfinder
{
    public static List<GridCellBehavior> FindPath(GridCellBehavior[,] grid, GridCellBehavior start, GridCellBehavior goal)
    {
        List<GridCellBehavior> openSet = new List<GridCellBehavior>();
        HashSet<GridCellBehavior> closedSet = new HashSet<GridCellBehavior>();

        Dictionary<GridCellBehavior, GridCellBehavior> cameFrom = new Dictionary<GridCellBehavior, GridCellBehavior>();
        Dictionary<GridCellBehavior, float> gScore = new Dictionary<GridCellBehavior, float>();
        Dictionary<GridCellBehavior, float> fScore = new Dictionary<GridCellBehavior, float>();

        openSet.Add(start);
        gScore[start] = 0;
        fScore[start] = Heuristic(start, goal);

        while (openSet.Count > 0)
        {
            openSet.Sort((a, b) => fScore[a].CompareTo(fScore[b]));
            GridCellBehavior current = openSet[0];

            if (current == goal)
                return ReconstructPath(cameFrom, current);

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (var neighbor in GetNeighbors(grid, current))
            {
                if (neighbor.cellType == GridCellBehavior.CellType.Obstacle)
                    continue;

                if (closedSet.Contains(neighbor))
                    continue;

                float tentativeG = gScore[current] + 1;

                if (!openSet.Contains(neighbor))
                    openSet.Add(neighbor);
                else if (tentativeG >= gScore[neighbor])
                    continue;

                cameFrom[neighbor] = current;
                gScore[neighbor] = tentativeG;
                fScore[neighbor] = tentativeG + Heuristic(neighbor, goal);
            }
        }

        return null;
    }

    static float Heuristic(GridCellBehavior a, GridCellBehavior b)
    {
        return Mathf.Abs(a.gridX - b.gridX) + Mathf.Abs(a.gridY - b.gridY);
    }

    static List<GridCellBehavior> ReconstructPath(Dictionary<GridCellBehavior, GridCellBehavior> cameFrom, GridCellBehavior current)
    {
        List<GridCellBehavior> path = new List<GridCellBehavior>();
        while (cameFrom.ContainsKey(current))
        {
            path.Add(current);
            current = cameFrom[current];
        }
        path.Reverse();
        return path;
    }

    static List<GridCellBehavior> GetNeighbors(GridCellBehavior[,] grid, GridCellBehavior cell)
    {
        List<GridCellBehavior> neighbors = new List<GridCellBehavior>();

        int x = cell.gridX;
        int y = cell.gridY;

        TryAdd(grid, neighbors, x + 1, y);
        TryAdd(grid, neighbors, x - 1, y);
        TryAdd(grid, neighbors, x, y + 1);
        TryAdd(grid, neighbors, x, y - 1);

        return neighbors;
    }

    static void TryAdd(GridCellBehavior[,] grid, List<GridCellBehavior> list, int x, int y)
    {
        int size = grid.GetLength(0);
        if (x >= 0 && y >= 0 && x < size && y < size)
            list.Add(grid[x, y]);
    }
}
