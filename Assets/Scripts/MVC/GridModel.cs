using System;
using System.Collections.Generic;
using UnityEngine;

public class GridModel
{
    private CellState[,] cells;
    private int rows;
    private int columns;

    private float cellWidthPercent;
    private float cellHeightPercent;
    private float spacingWidthPercent;
    private float spacingHeightPercent;

    private Vector2 cachedCellSize;
    private Vector2 cachedSpacing;
    private Vector2 lastCanvasSize;

    public int Rows => rows;
    public int Columns => columns;
    public Vector2 CellSize => cachedCellSize;
    public Vector2 Spacing => cachedSpacing;

    public event Action<int, int, CellState> OnCellStateChanged;
    public event Action<Vector2, Vector2> OnGridSizeChanged; 

    public GridModel(int rows, int columns, float cellWidthPercent, float cellHeightPercent,
                     float spacingWidthPercent, float spacingHeightPercent)
    {
        this.rows = rows;
        this.columns = columns;
        this.cellWidthPercent = cellWidthPercent;
        this.cellHeightPercent = cellHeightPercent;
        this.spacingWidthPercent = spacingWidthPercent;
        this.spacingHeightPercent = spacingHeightPercent;

        cells = new CellState[rows, columns];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                cells[r, c] = new CellState(r, c);
            }
        }
    }

    public void UpdateGridSizes(Vector2 canvasSize)
    {
        if (canvasSize == lastCanvasSize) return;

        lastCanvasSize = canvasSize;

        cachedCellSize = new Vector2(
            canvasSize.x * (cellWidthPercent / 100f),
            canvasSize.y * (cellHeightPercent / 100f)
        );

        cachedSpacing = new Vector2(
            canvasSize.x * (spacingWidthPercent / 100f),
            canvasSize.y * (spacingHeightPercent / 100f)
        );

        OnGridSizeChanged?.Invoke(cachedCellSize, cachedSpacing);
    }

    public Color CalculateCellColor(int row, Color baseColor, float colorVariationRange)
    {
        bool isEvenRow = row % 2 == 0;
        float baseValue = isEvenRow ? 0.9f : 1f;
        float variation = UnityEngine.Random.Range(-0.06f, 0f);
        float finalValue = Mathf.Clamp01(baseValue + variation);

        return new Color(finalValue, finalValue, finalValue, baseColor.a);
    }

    public CellState GetCell(int row, int column)
    {
        if (row >= 0 && row < rows && column >= 0 && column < columns)
            return cells[row, column];
        return null;
    }

    public bool CanPlaceDefense(int row, int column)
    {
        CellState cell = GetCell(row, column);
        return cell != null && !cell.IsOccupied;
    }

    public bool PlaceDefense(int row, int column, DefenseData defense)
    {
        CellState cell = GetCell(row, column);
        if (cell != null && !cell.IsOccupied)
        {
            cell.IsOccupied = true;
            cell.PlacedDefense = defense;
            OnCellStateChanged?.Invoke(row, column, cell);
            return true;
        }
        return false;
    }

    public void RemoveDefense(int row, int column)
    {
        CellState cell = GetCell(row, column);
        if (cell != null && cell.IsOccupied)
        {
            cell.IsOccupied = false;
            cell.PlacedDefense = null;
            OnCellStateChanged?.Invoke(row, column, cell);
        }
    }

    public DefenseCardController GetDefenseControllerAt(int row, int column)
    {
        CellState cell = GetCell(row, column);
        if (cell != null && cell.IsOccupied && cell.PlacedDefense != null)
        {
            return cell.PlacedDefense.CardController;
        }
        return null;
    }
}

public class CellState
{
    public int Row { get; private set; }
    public int Column { get; private set; }
    public bool IsOccupied { get; set; }
    public DefenseData PlacedDefense { get; set; }

    public CellState(int row, int column)
    {
        Row = row;
        Column = column;
        IsOccupied = false;
    }
}

public class DefenseData
{
    public CardData CardData { get; set; }
    public DefenseCardController CardController { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
}