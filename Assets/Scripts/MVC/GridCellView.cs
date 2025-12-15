using UnityEngine;
using UnityEngine.UI;

public class GridCellView : MonoBehaviour
{
    private Image cellImage;

    private Color emptyColor;
    private Color occupiedColor;
    private Color hoverColor;

    public int Row { get; private set; }
    public int Column { get; private set; }
    public RectTransform RectTransform { get; private set; }

    private void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
        cellImage = GetComponent<Image>();
    }

    public void Initialize(int row, int column, Color empty, Color occupied, Color hover)
    {
        Row = row;
        Column = column;
        emptyColor = empty;
        occupiedColor = occupied;
        hoverColor = hover;

        if (cellImage == null)
            cellImage = GetComponent<Image>();

        SetEmpty();
    }

    public void SetEmpty()
    {
        if (cellImage != null)
            cellImage.color = emptyColor;
    }

    public void SetOccupied(bool occupied)
    {
        if (cellImage != null)
            cellImage.color = occupied ? occupiedColor : emptyColor;
    }

    public void SetHover()
    {
        if (cellImage != null)
            cellImage.color = hoverColor;
    }
}