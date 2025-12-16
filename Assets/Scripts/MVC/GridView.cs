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
    private Vector2 cachedCellSize;
    private Vector2 cachedSpacing;
    private Canvas rootCanvas;

    public Vector2 CellSize => cachedCellSize;
    public Vector2 Spacing => cachedSpacing;
    public RectTransform GridContainer => gridContainer;

    private void Awake()
    {
        rootCanvas = GetComponentInParent<Canvas>();
    }

    private void Start()
    {
        UpdateGridSizes();
    }

    private void Update()
    {
        UpdateGridSizes();
    }

    private void UpdateGridSizes()
    {
        if (rootCanvas == null) return;

        RectTransform canvasRect = rootCanvas.GetComponent<RectTransform>();
        float referenceWidth = canvasRect.rect.width;
        float referenceHeight = canvasRect.rect.height;

        cachedCellSize = new Vector2(
            referenceWidth * (cellWidthPercent / 100f),
            referenceHeight * (cellHeightPercent / 100f)
        );

        cachedSpacing = new Vector2(
            referenceWidth * (spacingWidthPercent / 100f),
            referenceHeight * (spacingHeightPercent / 100f)
        );

        if (gridLayoutGroup != null)
        {
            gridLayoutGroup.cellSize = cachedCellSize;
            gridLayoutGroup.spacing = cachedSpacing;
        }
    }

    public void Initialize(int rows, int columns)
    {
        UpdateGridSizes();
        SetupGridLayout(columns);
        CreateCellViews(rows, columns);
    }

    private void SetupGridLayout(int columns)
    {
        if (gridLayoutGroup == null)
            gridLayoutGroup = gridContainer.GetComponent<GridLayoutGroup>();

        if (gridLayoutGroup == null)
            gridLayoutGroup = gridContainer.gameObject.AddComponent<GridLayoutGroup>();

        gridLayoutGroup.cellSize = cachedCellSize;
        gridLayoutGroup.spacing = cachedSpacing;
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
                GameObject cellObj = new GameObject($"Cell_{row}_{col}");
                cellObj.transform.SetParent(gridContainer);
                RectTransform cellRect = cellObj.AddComponent<RectTransform>();
                cellRect.localScale = Vector3.one;

                Image cellImage = cellObj.AddComponent<Image>();
                cellImage.color = emptyColor;

                if (cellSprite != null)
                {
                    cellImage.sprite = cellSprite;
                    cellImage.type = Image.Type.Sliced;
                }

                bool isEvenRow = row % 2 == 0;

                float baseValue = isEvenRow ? 0.9f : 1f;
                float variation = Random.Range(-0.06f, 0f);

                float finalValue = Mathf.Clamp01(baseValue + variation);
                Color rowColor = new Color(finalValue, finalValue, finalValue, 1f);
                cellImage.color = rowColor;

                GridCellView cellView = cellObj.AddComponent<GridCellView>();
                cellView.Initialize(row, col, rowColor, rowColor, hoverColor);

                cellViews[row, col] = cellView;
            }
        }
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