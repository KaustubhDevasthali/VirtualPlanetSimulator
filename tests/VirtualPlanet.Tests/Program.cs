using VirtualPlanet.Kernel;

(string Name, Action Run)[] tests =
[
    (nameof(TickStartsAtZeroAndAdvancesByOne), TickStartsAtZeroAndAdvancesByOne),
    (nameof(IdenticalInputsProduceIdenticalHistory), IdenticalInputsProduceIdenticalHistory),
    (nameof(InventoryAndDemandBalanceOverManyTicks), InventoryAndDemandBalanceOverManyTicks),
    (nameof(ProductionCanMeetDemandInTheSameTick), ProductionCanMeetDemandInTheSameTick),
    (nameof(ShortfallDoesNotCarryForward), ShortfallDoesNotCarryForward),
    (nameof(NegativeInputsAreRejected), NegativeInputsAreRejected),
    (nameof(OverflowLeavesStateUnchanged), OverflowLeavesStateUnchanged)
];

var failures = 0;
foreach (var test in tests)
{
    try
    {
        test.Run();
        Console.WriteLine($"PASS {test.Name}");
    }
    catch (Exception exception)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {test.Name}: {exception}");
    }
}

Console.WriteLine($"{tests.Length - failures} passed, {failures} failed");
return failures == 0 ? 0 : 1;

static void TickStartsAtZeroAndAdvancesByOne()
{
    var simulation = new InventorySimulation(7, 0, 0);
    Equal(0L, simulation.Tick);
    Equal(7L, simulation.Inventory);
    Equal(1L, simulation.Step().Tick);
    Equal(2L, simulation.Step().Tick);
    Equal(2L, simulation.Tick);
    Equal(7L, simulation.Inventory);
}

static void IdenticalInputsProduceIdenticalHistory()
{
    var first = new InventorySimulation(5, 3, 5);
    var second = new InventorySimulation(5, 3, 5);

    for (var step = 0; step < 20; step++)
    {
        Equal(first.Step(), second.Step());
    }
}

static void InventoryAndDemandBalanceOverManyTicks()
{
    foreach (var (production, demand) in new[] { (3L, 5L), (5L, 3L), (0L, 0L) })
    {
        const long initialInventory = 5;
        var simulation = new InventorySimulation(initialInventory, production, demand);
        var cumulativeProduced = 0L;
        var cumulativeConsumed = 0L;

        for (var step = 0; step < 20; step++)
        {
            var before = simulation.Inventory;
            var result = simulation.Step();
            Equal(before, result.OpeningInventory);
            Equal(production, result.Produced);
            Equal(demand, result.Consumed + result.UnmetDemand);
            Equal(Math.Min(before + production, demand), result.Consumed);
            cumulativeProduced += result.Produced;
            cumulativeConsumed += result.Consumed;
            Equal(initialInventory + cumulativeProduced - cumulativeConsumed, result.ClosingInventory);
            Equal(result.ClosingInventory, simulation.Inventory);
        }
    }
}

static void ProductionCanMeetDemandInTheSameTick()
{
    var simulation = new InventorySimulation(0, 4, 3);
    Equal(new TickResult(1, 0, 4, 3, 0, 1), simulation.Step());
}

static void ShortfallDoesNotCarryForward()
{
    var simulation = new InventorySimulation(1, 3, 5);
    Equal(new TickResult(1, 1, 3, 4, 1, 0), simulation.Step());
    Equal(new TickResult(2, 0, 3, 3, 2, 0), simulation.Step());
}

static void NegativeInputsAreRejected()
{
    Throws<ArgumentOutOfRangeException>(() => new InventorySimulation(-1, 0, 0));
    Throws<ArgumentOutOfRangeException>(() => new InventorySimulation(0, -1, 0));
    Throws<ArgumentOutOfRangeException>(() => new InventorySimulation(0, 0, -1));
}

static void OverflowLeavesStateUnchanged()
{
    var simulation = new InventorySimulation(long.MaxValue - 1, 1, 0);
    Equal(long.MaxValue, simulation.Step().ClosingInventory);
    Throws<OverflowException>(() => simulation.Step());
    Equal(1L, simulation.Tick);
    Equal(long.MaxValue, simulation.Inventory);
}

static void Equal<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"Expected {expected}, got {actual}.");
    }
}

static void Throws<TException>(Action action) where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
}
