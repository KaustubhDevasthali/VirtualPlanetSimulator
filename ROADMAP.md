# Roadmap

Advance through small, runnable increments. Each phase has an acceptance check. Scale and scientific validity remain goals until measured against documented workloads and reference cases.

| Phase | Deliverable | Acceptance check |
| --- | --- | --- |
| P0 | Local C# scaffold with integer ticks and an inventory demo | Build the solution, run the CLI, and pass determinism and inventory checks. |
| P1 | Deterministic event ordering, explicit phases, and seeded random streams | Rerun an event log and get identical state, including when events share a tick. |
| P2 | Versioned local checkpoints, replay, and branching | Restore a checkpoint, replay its history, and verify that branches have isolated state. |
| P3 | Spherical geography, terrain, and continent generation | Generate the same world from the same seed and verify cell adjacency and geographic bounds. |
| P4 | Climate, hydrology, and natural resource deposits | Verify repeatable climate and drainage outputs and account for extraction and depletion. |
| P5 | Land use, aggregate agriculture, and resource accounting | Verify that land allocation respects capacity and that transfers and production balance. |
| P6 | Demographic cohorts, labor, housing, and settlement growth | Verify that migration conserves people and that housing and employment constrain growth in reference scenarios. |
| P7 | Industry, construction, and facility lifecycles | Verify that recipes, commissioning, maintenance, and retirement respect material and capacity constraints. |
| P8 | Markets, trade, wages, taxation, and financial ledgers | Verify balanced postings and reproduce a market response to a supply shock. |
| P9 | Transportation, routing, freight, and congestion | Verify route and capacity limits and trace shipments through delivery. |
| P10 | Electricity, water, waste, and municipal networks | Verify network balances and document outcomes during a synthetic service interruption. |
| P11 | Governance, public investment, and rule-based technology adoption | Branch a scenario, vary one policy, and trace the differences to model decisions. |
| P12 | Pollution, environmental hazards, and resilience | Replay a synthetic disruption and trace its effects and recovery across domains. |
| P13 | Local scenario tools, analytics, and interactive 2D and 3D exploration | Compare two branches and inspect indicators from the planet down to a facility. |
| P14 | Model validation, sensitivity analysis, and performance | Publish local reference scenarios, benchmark workloads, supported limits, and calibration assumptions. |
| P15 | Integrated planetary scenarios spanning centuries | Run, checkpoint, branch, and compare a long-horizon scenario at documented scale. |

## Architecture direction

Keep a headless simulation kernel in a modular local application. Give each domain explicit state ownership, ordered simulation phases, and versioned contracts for exchanging changes. Keep presentation and persistence outside the tick logic so the same scenario can run through the CLI and future interfaces. Start with fixed steps, then introduce scheduled events and slower domain cadences where they help model behavior.

C# and .NET are the current implementation. ASP.NET Core for a local interface, React with TypeScript and Three.js for visualization, and SQLite or DuckDB for local storage and analytics are candidates to evaluate as those phases begin.
