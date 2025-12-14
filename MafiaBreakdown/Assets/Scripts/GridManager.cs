using UnityEngine;
using UnityEngine.UI;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int rows = 5;
    [SerializeField] private int columns = 9;
    [SerializeField] private Vector2 cellSize = new Vector2(100f, 100f);
    [SerializeField] private Vector2 spacing = new Vector2(10f, 10f);

    [Header("References")]
    [SerializeField] private RectTransform gridContainer;

    [Header("Visual Debug")]
    [SerializeField] private Color gridColor = Color.green;
    [SerializeField] private bool showGizmos = true;

    private GridCell[,] gridCells;
    private GridLayoutGroup gridLayoutGroup;
    private bool isInitialized = false;

    public int Rows => rows;
    public int Columns => columns;
    public Vector2 CellSize => cellSize;
    public Vector2 Spacing => spacing;
    public RectTransform GridContainer => gridContainer;
    public bool IsInitialized => isInitialized;

    private void Awake()
    {
        InitializeGrid();
    }

    [ContextMenu("Initialize Grid")]
    public void InitializeGrid()
    {
        ClearGrid();
        SetupGridLayoutGroup();
        CreateGridCells();
        isInitialized = true;
    }

    private void SetupGridLayoutGroup()
    {
        if (gridLayoutGroup == null)
            gridLayoutGroup = gridContainer.GetComponent<GridLayoutGroup>();

        if (gridLayoutGroup == null)
            gridLayoutGroup = gridContainer.gameObject.AddComponent<GridLayoutGroup>();

        gridLayoutGroup.cellSize = cellSize;
        gridLayoutGroup.spacing = spacing;
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayoutGroup.constraintCount = columns;
        gridLayoutGroup.startCorner = GridLayoutGroup.Corner.UpperLeft;
        gridLayoutGroup.startAxis = GridLayoutGroup.Axis.Horizontal;
        gridLayoutGroup.childAlignment = TextAnchor.MiddleCenter;
    }

    private void CreateGridCells()
    {
        gridCells = new GridCell[rows, columns];

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                GameObject cellObj = new GameObject($"Cell_{row}_{col}"); //nom pour debug
                cellObj.transform.SetParent(gridContainer);

                Image cellImage = cellObj.AddComponent<Image>();
                cellImage.color = new Color(1f, 1f, 1f, 0.1f);

                GridCell cell = cellObj.AddComponent<GridCell>();
                cell.Row = row;
                cell.Column = col;

                gridCells[row, col] = cell;
            }
        }
    }

    private void ClearGrid()
    {
        if (gridContainer == null) return;

        for (int i = gridContainer.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(gridContainer.GetChild(i).gameObject);
        }

        gridCells = null;
        isInitialized = false;
    }

    public GridCell GetCell(int row, int column)
    {
        if (gridCells == null)
        {
            Debug.LogError("grid cells est null");
            return null;
        }

        if (row >= 0 && row < rows && column >= 0 && column < columns)
            return gridCells[row, column];

        Debug.LogWarning($"Cell a ({row}, {column}) est hors cadre");
        return null;
    }

    public void UpdateGridSettings(int newRows, int newColumns, Vector2 newCellSize, Vector2 newSpacing)
    {
        rows = newRows;
        columns = newColumns;
        cellSize = newCellSize;
        spacing = newSpacing;
        InitializeGrid();
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos || gridContainer == null) return;

        Gizmos.color = gridColor;

        Vector3 startPos = gridContainer.position;
        RectTransform rectTransform = gridContainer.GetComponent<RectTransform>();

        Vector2 pivot = rectTransform.pivot;
        float totalWidth = (columns * cellSize.x) + ((columns - 1) * spacing.x);
        float totalHeight = (rows * cellSize.y) + ((rows - 1) * spacing.y);

        startPos.x -= totalWidth * pivot.x;
        startPos.y += totalHeight * (1 - pivot.y);

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float xPos = startPos.x + (col * (cellSize.x + spacing.x));
                float yPos = startPos.y - (row * (cellSize.y + spacing.y));

                Vector3 cellCenter = new Vector3(xPos + cellSize.x * 0.5f, yPos - cellSize.y * 0.5f, startPos.z);

                DrawRect(cellCenter, cellSize);
            }
        }
    }

    private void DrawRect(Vector3 center, Vector2 size)
    {
        Vector3 topLeft = new Vector3(center.x - size.x * 0.5f, center.y + size.y * 0.5f, center.z);
        Vector3 topRight = new Vector3(center.x + size.x * 0.5f, center.y + size.y * 0.5f, center.z);
        Vector3 bottomRight = new Vector3(center.x + size.x * 0.5f, center.y - size.y * 0.5f, center.z);
        Vector3 bottomLeft = new Vector3(center.x - size.x * 0.5f, center.y - size.y * 0.5f, center.z);//merci les forums

        Gizmos.DrawLine(topLeft, topRight);
        Gizmos.DrawLine(topRight, bottomRight);
        Gizmos.DrawLine(bottomRight, bottomLeft);
        Gizmos.DrawLine(bottomLeft, topLeft);
    }
}