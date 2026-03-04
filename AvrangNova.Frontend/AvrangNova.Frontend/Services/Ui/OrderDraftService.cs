namespace AvrangNova.Frontend.Services.Ui;

public class OrderDraftService
{
    public QuickOrderDraft? Current { get; private set; }

    public void SetDraft(QuickOrderDraft draft)
    {
        Current = draft;
    }

    public void Clear()
    {
        Current = null;
    }
}

public sealed class QuickOrderDraft
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; } = 1;
    public string Color { get; init; } = "Obsidian";
}