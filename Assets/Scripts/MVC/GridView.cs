using UnityEngine;
using UnityEngine.UI;

public class GridView : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField][Range(0f, 100f)] private float cellWidthPercent = 10f;
    [SerializeField][Range(0f, 100f)] private float cellHeightPercent = 10f;
    [SerializeField][Range(0f, 10f)] private float spacingWidthPercent = 1f;
    [SerializeField][Range(0f, 10f)] private float spacingHeightPercent = 1f;

    [Header("References")]
    [SerializeField] private RectTransform gridContainer;

    [Header("Colors")]
    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.3f);
    [SerializeField] private Color occupiedColor = new Color(0.5f, 1f, 0.5f, 0.5f);
    [SerializeField] private Color hoverColor = new Color(1f, 1f, 0.5f, 0.5f);
    [SerializeField][Range(-1f, 0f)] private float colorVariation = 0.5f;

    [Header("Ground Texture")]
    [SerializeField] private Sprite cellSprite;

    private GridCellView[,] cellViews;
    private GridLayoutGroup gridLayoutGroup;
    private Canvas rootCanvas;
    private RectTransform canvasRect;

    public RectTransform GridContainer => gridContainer;
    public float CellWidthPercent => cellWidthPercent;
    public float CellHeightPercent => cellHeightPercent;
    public float SpacingWidthPercent => spacingWidthPercent;
    public float SpacingHeightPercent => spacingHeightPercent;

    private void Awake()
    {
        rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas != null)
        {
            canvasRect = rootCanvas.GetComponent<RectTransform>();
        }
    }

    public Vector2 GetCanvasSize()
    {
        if (canvasRect != null)
        {
            return new Vector2(canvasRect.rect.width, canvasRect.rect.height);
        }
        return Vector2.zero;
    }

    public void Initialize(int rows, int columns)
    {
        SetupGridLayout(columns);
        CreateCellViews(rows, columns);
    }

    public void UpdateGridLayoutSizes(Vector2 cellSize, Vector2 spacing)
    {
        if (gridLayoutGroup != null)
        {
            gridLayoutGroup.cellSize = cellSize;
            gridLayoutGroup.spacing = spacing;
        }
    }

    private void SetupGridLayout(int columns)
    {
        if (gridLayoutGroup == null)
            gridLayoutGroup = gridContainer.GetComponent<GridLayoutGroup>();

        if (gridLayoutGroup == null)
            gridLayoutGroup = gridContainer.gameObject.AddComponent<GridLayoutGroup>();

        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayoutGroup.constraintCount = columns;
        gridLayoutGroup.startCorner = GridLayoutGroup.Corner.UpperLeft;
        gridLayoutGroup.startAxis = GridLayoutGroup.Axis.Horizontal;
        gridLayoutGroup.childAlignment = TextAnchor.MiddleCenter;
    }

    private void CreateCellViews(int rows, int columns)
    {
        ClearCellViews();
        cellViews = new GridCellView[rows, columns];

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                cellViews[row, col] = CreateCellView(row, col);
            }
        }
    }

    private GridCellView CreateCellView(int row, int col)
    {
        GameObject cellObj = new GameObject($"Cell_{row}_{col}");
        cellObj.transform.SetParent(gridContainer);

        RectTransform cellRect = cellObj.AddComponent<RectTransform>();
        cellRect.localScale = Vector3.one;

        Image cellImage = cellObj.AddComponent<Image>();

        if (cellSprite != null)
        {
            cellImage.sprite = cellSprite;
            cellImage.type = Image.Type.Sliced;
        }

        GridCellView cellView = cellObj.AddComponent<GridCellView>();
        return cellView;
    }

    public void InitializeCellView(GridCellView cellView, int row, int col, Color calculatedColor)
    {
        cellView.Initialize(row, col, calculatedColor, occupiedColor, hoverColor);
    }

    public GridCellView GetCellView(int row, int column)
    {
        if (cellViews != null && row >= 0 && row < cellViews.GetLength(0) &&
            column >= 0 && column < cellViews.GetLength(1))
        {
            return cellViews[row, column];
        }
        return null;
    }

    public void UpdateCellState(int row, int column, bool isOccupied)
    {
        GridCellView cellView = GetCellView(row, column);
        if (cellView != null)
        {
            cellView.SetOccupied(isOccupied);
        }
    }

    public void ShowCellHover(int row, int column, bool show)
    {
        GridCellView cellView = GetCellView(row, column);
        if (cellView != null)
        {
            if (show)
                cellView.SetHover();
            else
                cellView.SetEmpty();
        }
    }

    private void ClearCellViews()
    {
        if (gridContainer == null) return;

        for (int i = gridContainer.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(gridContainer.GetChild(i).gameObject);
        }

        cellViews = null;
    }
}