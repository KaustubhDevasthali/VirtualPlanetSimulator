using System.Globalization;
using VirtualPlanet.Kernel;

const string usage = "Usage: VirtualPlanet.Cli [ticks] (a nonnegative integer, default 5)";

if (args is ["--help"] or ["-h"])
{
    Console.WriteLine(usage);
    return 0;
}

var ticks = 5;
if (args.Length > 1 ||
    (args.Length == 1 && !int.TryParse(args[0], NumberStyles.None, CultureInfo.InvariantCulture, out ticks)))
{
    Console.Error.WriteLine(usage);
    return 2;
}

var simulation = new InventorySimulation(initialInventory: 5, productionPerTick: 3, demandPerTick: 5);
Console.WriteLine("tick opening produced consumed unmet closing");

for (var step = 0; step < ticks; step++)
{
    var result = simulation.Step();
    Console.WriteLine(FormattableString.Invariant(
        $"{result.Tick} {result.OpeningInventory} {result.Produced} {result.Consumed} {result.UnmetDemand} {result.ClosingInventory}"));
}

return 0;
