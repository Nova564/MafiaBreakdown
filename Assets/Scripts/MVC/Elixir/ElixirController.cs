using UnityEngine;

public class ElixirController : MonoBehaviour
{
    [Header("Elixir Settings")]
    [SerializeField] private int maxElixir = 10;
    [SerializeField] private int startElixir = 5;
    [SerializeField] private float regenPerSecond = 1f;

    [Header("UI")]
    [SerializeField] private ElixirView elixirView;


    private ElixirModel elixirModel;
    private float regenTimer;

    private void Awake()
    {
        elixirModel = new ElixirModel(maxElixir, startElixir);

        if (elixirModel != null)
        {
            elixirModel.OnElixirChanged += elixirView.SetElixir;
        }
    }

    private void Update()
    {
        RegenerateElixir();
    }

    private void RegenerateElixir()
    {
        if (elixirModel.CurrentElixir >= elixirModel.MaxElixir)
            return;

        regenTimer += Time.deltaTime;

        if (regenTimer >= 1f)
        {
            int amount = Mathf.FloorToInt(regenTimer * regenPerSecond);
            regenTimer -= amount / regenPerSecond;

            elixirModel.AddElixir(amount);
        }
    }

    public bool CanSpend(int cost)
    {
        return elixirModel.CanSpend(cost);
    }

    public bool TrySpend(int cost)
    {
        return elixirModel.TrySpend(cost);
    }

    private void OnDestroy()
    {
        if (elixirModel != null && elixirView != null)
        {
            elixirModel.OnElixirChanged -= elixirView.SetElixir;
        }
    }
}