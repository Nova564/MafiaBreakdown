using System;

public class ElixirModel
{
    private int currentElixir;
    private int maxElixir;

    public int CurrentElixir => currentElixir;
    public int MaxElixir => maxElixir;

    public event Action<int, int> OnElixirChanged;

    public ElixirModel(int maxElixir, int startElixir)
    {
        this.maxElixir = Math.Max(0, maxElixir);
        this.currentElixir = Math.Clamp(startElixir, 0, this.maxElixir);

        NotifyChange();
    }

    public bool CanSpend(int amount)
    {
        return amount <= currentElixir;
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0)
            return true;

        if (!CanSpend(amount))
            return false;

        currentElixir = Math.Max(0, currentElixir - amount);

        NotifyChange();
        return true;
    }

    public void AddElixir(int amount)
    {
        if (amount <= 0)
            return;

        currentElixir += amount;
        currentElixir = Math.Min(currentElixir, maxElixir);

        NotifyChange();
    }

    public void SetMaxElixir(int newMax)
    {
        maxElixir = Math.Max(0, newMax);
        currentElixir = Math.Min(currentElixir, maxElixir);

        NotifyChange();
    }

    private void NotifyChange()
    {
        OnElixirChanged?.Invoke(currentElixir, maxElixir);
    }
}