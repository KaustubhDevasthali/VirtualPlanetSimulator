namespace VirtualPlanet.Kernel;

public sealed class InventorySimulation
{
    private readonly long productionPerTick;
    private readonly long demandPerTick;

    public InventorySimulation(long initialInventory, long productionPerTick, long demandPerTick)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(initialInventory);
        ArgumentOutOfRangeException.ThrowIfNegative(productionPerTick);
        ArgumentOutOfRangeException.ThrowIfNegative(demandPerTick);

        Inventory = initialInventory;
        this.productionPerTick = productionPerTick;
        this.demandPerTick = demandPerTick;
    }

    public long Tick { get; private set; }

    public long Inventory { get; private set; }

    public TickResult Step()
    {
        var nextTick = checked(Tick + 1);
        var openingInventory = Inventory;
        var available = checked(openingInventory + productionPerTick);
        var consumed = Math.Min(available, demandPerTick);
        var closingInventory = available - consumed;

        Tick = nextTick;
        Inventory = closingInventory;

        return new TickResult(
            nextTick, openingInventory, productionPerTick, consumed,
            demandPerTick - consumed, closingInventory);
    }
}

public readonly record struct TickResult(
    long Tick,
    long OpeningInventory,
    long Produced,
    long Consumed,
    long UnmetDemand,
    long ClosingInventory);
