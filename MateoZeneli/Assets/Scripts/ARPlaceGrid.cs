using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ARPlaceGrid : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public GameObject cellPrefab;
    public int gridSize = 10;
    public float cellSize = 0.4f;

    bool gridPlaced = false;

    void Start()
    {
        GridManager.Instance.InitializeGrid();
    }

    void Update()
    {
        if (!gridPlaced && Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);

            if (t.phase == TouchPhase.Began)
                TryPlaceGrid(t.position);
        }
    }

    void TryPlaceGrid(Vector2 pos)
    {
        List<ARRaycastHit> hits = new List<ARRaycastHit>();

        if (raycastManager.Raycast(pos, hits, TrackableType.Planes))
        {
            Pose hitPose = hits[0].pose;

            GenerateGrid(hitPose.position);

            gridPlaced = true;
        }
    }

    void GenerateGrid(Vector3 origin)
    {
        float offset = (gridSize * cellSize) / 2f;

        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                Vector3 pos = new Vector3(
                    origin.x + (x * cellSize - offset),
                    origin.y,
                    origin.z + (y * cellSize - offset));

                GameObject cellObj = Instantiate(cellPrefab, pos, Quaternion.identity);

                GridCellBehavior cell = cellObj.GetComponent<GridCellBehavior>();

                GridManager.Instance.RegisterCell(cell, x, y);
            }
        }

        Debug.Log("Griglia generata!");
    }
}
