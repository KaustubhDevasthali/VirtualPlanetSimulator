# Virtual Planet

Virtual Planet is a local simulation platform in development for exploring how synthetic civilizations, economies, and infrastructure could evolve over hundreds of simulated years. It is intended for researchers, educators, urban and infrastructure planners, and simulation enthusiasts who want to run controlled experiments and compare scenarios.

## Project vision

Generate seeded planets with continents, oceans, mountains, rivers, climate zones, and resource deposits. Set initial demographic and economic conditions, then observe how villages, towns, cities, and industrial regions develop. Development should emerge from explicit rules, physical constraints, and economic incentives.

For example, opening a mine could create jobs, attract workers, increase housing and electricity demand, and change trade routes. When the deposit runs out, the same models should explain whether the region diversifies or declines. Each model needs documented units, assumptions, and validation before its output can support real-world conclusions.

The planned simulation connects these domains:

- **Kernel and scenarios** — virtual time, ordered events, reproducible seeds, state management, checkpoints, replay, and branching.
- **Planet and environment** — geography, climate, hydrology, land use, resource distribution and depletion, pollution, and natural hazards.
- **People and settlements** — synthetic demographic and employment cohorts, migration, housing, and urban growth.
- **Industry and economy** — agriculture, extraction, manufacturing, construction, markets, logistics, wages, taxation, and material and financial accounting.
- **Infrastructure** — transportation, electricity, water, and municipal services with capacity, maintenance, and retirement.
- **Governance and technology** — configurable policies, public investment, technology prerequisites, and adoption.
- **Visualization and analytics** — pause and accelerate time, rewind and branch, compare scenarios, and explore 2D and 3D views from the planet down to individual facilities.

The long-term scale goal is millions of represented inhabitants and thousands of interconnected settlements and facilities. Aggregation and configurable simulation detail will help manage that scale. The main engineering challenge is preserving reproducible ordering and consistent accounting when domains depend on each other, while keeping the simulation fast enough for centuries-long runs.

## What runs today

The .NET 10 solution has a reusable C# kernel, a small CLI, and an executable test suite. The kernel starts at tick zero and advances by one integer tick per call to `Step()`. Each tick adds production first, then fulfills demand up to available stock. Stock carries forward, and unmet demand is reported for its tick. The accounting identity is `closing = opening + produced - consumed`. Tick and inventory arithmetic use signed 64-bit integers, and overflow leaves the previous state intact.

The CLI starts with 5 units of a single abstract resource, produces 3 per tick, and requests 5 per tick. Tick 3 consumes the final unit of stored inventory and leaves 1 unit of demand unmet. Kernel callers can choose their own nonnegative initial inventory, production, and demand.

### Current limitations

The scaffold uses one in-memory inventory with fixed rates, one producer, one consumer, and abstract ticks with no calendar mapping. World generation, multiple inventories, event scheduling, seeded randomness, persistence, rewind and branching, economic and infrastructure models, and interactive visualization are future work. This inventory example has no scientific calibration or planetary-scale performance measurements.

## Run locally

Install a .NET 10 SDK and run from the repository root. The solution uses only the SDK and standard library, including for tests.

```sh
dotnet build VirtualPlanet.slnx --disable-build-servers -m:1
dotnet run --project src/VirtualPlanet.Cli --no-build -- 5
dotnet run --project tests/VirtualPlanet.Tests --no-build
```

The CLI defaults to five ticks and accepts a nonnegative tick count or `--help`. The test executable reports each result and exits with a nonzero status if any check fails.

See [ROADMAP.md](ROADMAP.md) for planned increments, [PROJECT_RESTRICTIONS.md](PROJECT_RESTRICTIONS.md) for project boundaries, and [LICENSE](LICENSE) for the MIT license.
