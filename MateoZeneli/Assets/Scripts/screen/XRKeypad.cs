using UnityEngine;
using TMPro;

public class XRKeypad : MonoBehaviour
{
    [Header("Pantalla __ x __")]
    public TMP_Text dimensionLabel;

    [Header("Grid Generator")]
    public GridGenerator gridGenerator;
    public GameObject ColorPalettePanel;

    // valor que escribe el usuario
    private string currentNumber = "";
    private int? rows = null;
    private int? columns = null;

    private enum Mode { Rows, Columns }
    private Mode mode = Mode.Rows;

    public void OnNumberPress(string n)
    {
        currentNumber += n;
        UpdateLabel();
    }

    public void OnDelete()
    {
        if (currentNumber.Length > 0)
            currentNumber = currentNumber.Substring(0, currentNumber.Length - 1);

        UpdateLabel();
    }

    public void OnOk()
    {
        if (string.IsNullOrEmpty(currentNumber))
            return;

        int value = int.Parse(currentNumber);

        if (mode == Mode.Rows)
        {
            rows = value;
            mode = Mode.Columns;
        }
        else
        {
            columns = value;
        }

        currentNumber = "";
        UpdateLabel();

        // ✅ Si ya tenemos filas y columnas -> generar matriz
        if (rows.HasValue && columns.HasValue)
        {
            gridGenerator.GenerateGrid(columns.Value, rows.Value);
            ColorPalettePanel.SetActive(true);

            // 🔻 Ocultar keypad y letrero
            if (dimensionLabel != null)
                dimensionLabel.gameObject.SetActive(false);

            gameObject.SetActive(false); // KeypadXR entero se esconde
        }
    }

    private void UpdateLabel()
    {
        string r = rows.HasValue ? rows.Value.ToString()
                                 : (mode == Mode.Rows ? currentNumber : "__");

        string c = columns.HasValue ? columns.Value.ToString()
                                    : (mode == Mode.Columns ? currentNumber : "__");

        if (dimensionLabel != null)
            dimensionLabel.text = $"{r} x {c}";
    }
}
