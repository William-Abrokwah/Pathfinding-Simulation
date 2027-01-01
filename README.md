# Pathfinding Simulation

A 3D simulation created in Unity3D where characters order items from houses and delivery bots bring them over, all pathfinding with a custom A* implementation through a level whose terrain keeps changing.

<!-- Add your video or screenshot here:
Video Preview: https://youtu.be/...
-->

## 📌 Introduction / Overview

This project explores dynamic pathfinding. Each run fills a bounded level with `n` characters, `n` houses, and `n` delivery bots at random positions. Climate regions (fire, flood, desert, and plants) appear and disappear every few seconds, changing which routes are safe and how fast agents can move. Every agent has to replan around the terrain, the houses, and each other. The pathfinding is written from scratch, without Unity's NavMesh or any external pathfinding library.

## 🚀 Features (MVP)

* **Random Level Generation:** Houses, characters, and bots spawn on a 40x30 grid with no initial overlap. Houses take up 2x2 cells and always have at least one free cell around them.

* **Custom A\* Pathfinding:** Agents move in 8 directions between cell centers, without cutting the corners of houses. Terrain costs are part of the search, so agents look for the fastest path rather than the shortest.

* **Dynamic Climate Regions:** The simulation maintains 10 non-overlapping regions, each a regular polygon with 3-6 sides and a random type, size, position, and rotation. A region lasts 3-5s and is replaced shortly after it disappears.

* **Agent Avoidance:** An agent claims its next cell before entering it, so two agents never share a cell. A blocked agent waits briefly, then plans a new path.

* **Delivery System:** Each order goes to the closest idle bot, which travels to the house, pauses, travels to the character, and pauses again. Orders not delivered within 10s are cancelled.

* **Plant-Seeking Characters:** Every 1s, a character that is not already walking or standing in plants looks for the closest plant region with space and heads there.

* **Live Stats:** Path requests, path failures, and order counts are logged to the Console every 5s.

### Climate Effects

| Region | Outline | Characters | Bots |
| --- | --- | --- | --- |
| Fire | Red | Avoided when planning | Avoided when planning |
| Flood | Blue | 0.25x speed | 0.25x speed |
| Desert | Yellow | 0.5x speed | 0.5x speed |
| Plants | Green | 1.5x speed | No effect |

## 🧠 How It Works

**Pathfinding.** Each agent runs its own A* search using `f(n) = g(n) + h(n)`. The cost of entering a cell is the distance multiplied by its terrain cost (flood 4, desert 2, plants 0.67, normal 1). The heuristic is the straight-line distance multiplied by 0.67, the cheapest terrain cost, so it never overestimates the remaining cost.

**Other agents.** Occupied cells within 3 cells of the start are treated as blocked. Agents farther away are ignored, since they will probably have moved by the time the path gets there.

**Terrain changes.** When a new region appears, the grid notifies all agents, and those with a destination replan. An agent that is between two cells, plans from the cell it is entering.

**Deliveries.** Bots follow a small state machine: `Idle → GoingToHouse → PausingAtHouse → GoingToCharacter → PausingAtCharacter → Idle`. A cancelled order sends the bot straight back to `Idle`.

## 🛠️ Tech Stack / Tools

* Unity 6 (6000.3.24f1)
* Universal Render Pipeline
* C#

## ⚙️ Installation / Running the Project

1. **Clone the Repository:**

```
git clone https://github.com/William-Abrokwah/Pathfinding-Simulation.git
```

2. **Open in Unity:**

* Launch Unity Hub.
* Click Add -> Add project from disk.
* Select the cloned repository folder.
* Open it using Unity 6000.3.24f1.

3. **Run the Simulation:**

* In the Project tab, open `Assets/Scenes/SampleScene.unity`.
* Press the Play button at the top of the Unity Editor.

## 📖 Usage

The simulation runs on its own, with no player controls.

* **Change the number of agents:** Select `GameManager` in the Hierarchy and set `N` in the Inspector before pressing Play. The scene is set to 5.
* **Change the climate:** `Number Of Regions` is on `GameManager`. Region size and lifetime are on `ClimateManager`.
* **View the stats:** Open the Console window while the simulation runs.
* **View the paths:** Turn on Gizmos to see each agent's current path in yellow, house cells in red, and climate cells in pink.

## ⚠️ Limitations

* Agents plan around fire, but do not prioritize leaving a fire region that spawns on top of them.
* Every agent with a destination replans when a new region appears, even if its path is not affected.
* Bots do not retry a failed path. A bot that was stopped waits until the order is cancelled, and a bot that was mid-step treats the cell it is entering as its destination.
* A bot heads to where the character was when it left the house, and does not follow a character who moves.
* Plant regions only count agents already inside, not those on their way, so several characters can head for the same spot.
* A cell belongs to a region only if its center is inside, so region edges are not precise.
* Two agents can deadlock in a one-cell gap between houses.
