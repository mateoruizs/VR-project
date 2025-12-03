using UnityEngine;

public class GridCellBehavior : MonoBehaviour
{
    public int gridX;
    public int gridY;


    public enum CellType { Free, Start, Pick, Goal, Obstacle, Path }
    public CellType cellType = CellType.Free;

    private Renderer rend;
    private Color originalColor;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
        UpdateColor();
    }

    public void SetType(CellType newType)
    {
        cellType = newType;
        UpdateColor();
    }

    public void SetHighlight(bool on)
    {
        rend.material.color = on ? Color.white : GetColorForType();
    }

    void UpdateColor()
    {
        rend.material.color = GetColorForType();
    }

    Color GetColorForType()
    {
        switch (cellType)
        {
            case CellType.Free:     
                return Color.gray;

            case CellType.Start:    
                return Color.yellow;

            case CellType.Pick:     
                return Color.green;

            case CellType.Goal:     
                return Color.blue;

            case CellType.Obstacle: 
                return Color.red;

            case CellType.Path:     
                return new Color(1f, 0.5f, 0f);   // ARANCIONE per il percorso
        }

        return Color.gray;
    }
}
