using System;
using System.Collections.Generic;
using UnityEngine;

public class GridModel
{
    private CellState[,] cells;
    private int rows;
    private int columns;

    public int Rows => rows;
    public int Columns => columns;

    public event Action<int, int, CellState> OnCellStateChanged;

    public GridModel(int rows, int columns)
    {
        this.rows = rows;
        this.columns = columns;
        cells = new CellState[rows, columns];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                cells[r, c] = new CellState(r, c);
            }
        }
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