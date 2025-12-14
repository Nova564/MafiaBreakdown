using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 100f;//pixel/s

    [Header("Visual")]
    [SerializeField] private Image enemyImage;
    [SerializeField] private Color enemyColor = Color.red;

    private RectTransform rectTransform;
    private int rowIndex;
    private Vector2 targetPosition;
    private bool isMoving = true;

    public int RowIndex => rowIndex;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (enemyImage == null)
            enemyImage = GetComponent<Image>();

        if (enemyImage != null)
            enemyImage.color = enemyColor;
    }

    private void Update()
    {
        if (!isMoving) return;
        rectTransform.anchoredPosition += Vector2.left * moveSpeed * Time.deltaTime;
    }

    public void Initialize(int row, Vector2 startPosition, float speed)
    {
        rowIndex = row;
        rectTransform.anchoredPosition = startPosition;
        moveSpeed = speed;
        isMoving = true;
    }

    public void StopMovement()
    {
        isMoving = false;
    }

    public void ResumeMovement()
    {
        isMoving = true;
    }

    public void OnReachedBase()
    {
        //gérer le gameover et sa logique ici (je crois faut faire un mvc pour ça aussi)
        Debug.Log($"Enemy a la ligne  {rowIndex} a toucher base c'est lose");
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
            spawner.OnEnemyDestroyed(this);
    }
}