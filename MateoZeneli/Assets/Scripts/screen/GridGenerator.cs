using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GridGenerator : MonoBehaviour
{
    public GameObject cellPrefab;              // Prefab de cada celda
    public RectTransform gridContainer;        // Panel donde se colocan las celdas
    public GridLayoutGroup gridLayout;         // Layout que organiza la rejilla

    public void GenerateGrid(int columns, int rows)
    {
        // Limpiar celdas anteriores
        foreach (Transform child in gridContainer)
            Destroy(child.gameObject);

        // Configurar número de columnas
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = columns;

        // Ajustar tamaño de celdas
        ResizeCells(columns, rows);

        // Crear las nuevas celdas
        int total = rows * columns;

       for (int i = 0; i < total; i++)
        {
            GameObject newCell = Instantiate(cellPrefab, gridContainer);
            newCell.name = $"Cell_{i}";
            newCell.SetActive(true);

            TextMeshProUGUI txt = newCell.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null)
                txt.text =  " ";
                
        }
        
        Debug.Log($"Rejilla generada: {rows} x {columns} ({total} celdas)");
    }

    private void ResizeCells(int columns, int rows)
    {
        float width = gridContainer.rect.width;
        float height = gridContainer.rect.height;

        float cellWidth = width / columns;
        float cellHeight = height / rows;

        float size = Mathf.Min(cellWidth, cellHeight);

        if (size < 20f)
            size = 20f;

        gridLayout.cellSize = new Vector2(size, size);
    }
}
