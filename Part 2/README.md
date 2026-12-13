# Part 2

***Please note:** The bottom of this README contains the original GDD in `README.md` format, which can also be found under the `Part 1` folder.*

<details>
<summary> Original GDD </summary>

## AI Demo

*GMPR2010: Artificial Intelligence for Games*

### Competitive Terrain-Based Maze

#### Project Information

| Field |  |
| - | - |
| Student Name | -Ryker Cardozo- |
| Project Title | -Competitive Terrain-Based Maze- |
| Date | 2026-12-03 |
| Project-Management Tool | Notion (Databases) |

#### AI Demo Overview

##### Demo Concept

```
The demo features a terrain-focused maze in which two agents compete to get to a prize first, with a third agent aiming to sabotage both. The navigator agent uses A* to find the shortest possible route, the terrain specialist agent uses weighted A* to get the lowest-cost route based on terrain movement costs, and the saboteur temporarily blocks off random eligible tiles to disrupt the other two agents’ pathfinding. As the environment changes, the navigation agents are required to recalculate their paths to the prize, effectively demonstrating A* decision-making, finite state machines, and dynamic pathfinding
```

##### Agent Summary

| Agent | Primary Behaviour | Brief Role | Planned FSM |
| - | - | - | - |
| Agent 1 | Shortest-Path (A*) Navigation | Attempts to reach the prize using the shortest available path. | FSM 1 |
| Agent 2 | Environmental Sabotage | Randomly selects and temporarily blocks currently accessible tiles, rendering them inaccessible. <BR><BR>Does not navigate towards the prize but rather aims to make it harder for the other two agents. | FSM 2 |
| Agent 3 | Terrain-Based (A*) Navigation | Prioritizes favourable terrain over other terrain, when possible, while attempting to reach the prize first. | FSM 1 |

##### Player Role / Interaction

```
Player interaction is via UI controls that allow the player to control the environment by disabling specific terrain types. Toggling these environments on and off force the agents to re-calculate their paths to find the best possible route to the prize, based on their specific navigation types.

Additionally, the player can choose to move the prize to a new tile, which also forces the AI agents to recalculate their paths to the new destination.
```

##### Environment

```
The environment itself is a top-down view of an 8x8 grid, with the possibility for larger grids (if additional grids are added, the player will be able to select a grid size on the UI).

The currently planned terrain types include tundra, mountains, plains, forest, and bodies of water.

Terrain accessibility is chosen by the player, but the saboteur can also block off currently accessible tiles.

Each agent is spawned in a different area of the map.
```

#### Project Scope

| Feature or System | Core | Minimum Requirement Addressed | Brief Description | Estimated Total Time |
| - | - | - | - | - |
| Agent 1 | Core | Agent | Finds shortest route using A*, avoids inaccessible tiles, and recalculates route when a path is blocked or the prize is moved. | 1 hr 15 mins |
| Agent 2 | Core | Agent | Randomly selects tiles to block to prevent the other agents from accessing them, changes the available paths, and forces the other agents to recalculate their paths as they go. | 1 hr 15 mins |
| Agent 3 | Core | Agent | Prefers set terrains over others by avoiding specific terrains when possible and recalculates if accessibility to a specific terrain is limited. | 1 hr 15 mins |
| FSM System | Core | FSM | Implements two finite state machines, one shared by the navigation and terrain specialist agents, and the other for the saboteur agent. The navigation FSM is used to determine the navigation behaviour of the two agents, while the sabotage FSM controls the saboteur’s tile selection, cooldown, and sabotage. | 4 hrs 20 mins (~2 hours/FSM) |
| A* Pathfinding | Core | A* | Implements both regular A* (navigator agent) and weighted A* (terrain specialist agent) to allow the agents to calculate their respective routes based on tile accessibility and terrain movement costs. | 3 hrs 45 mins |
| Scene / Environment | Core | Single environment/demo | Creates the grid-style environment, assigns terrain types, agent starting positions, prize location, and includes UI controls for the player to allow dynamic changes to the terrain accessibility and prize relocation. | 6 hours |
| Path Visualization | Optional | Supporting feature | Displays current planned path for both agents. | 1 hr 40 mins |
| Scoreboard | Optional | Supporting feature | Shows the current path cost for the agents, as well as which agent reached the prize first. | 1 hr 40 mins |

#### Main Game Loop Algorithm

```
START

  INITIALIZE grid // generate an 8 by 8 GRID
  
  FOR EACH tile IN grid DO
    ASSIGN terrainType
  ENDFOR
  
  SET movementCost // cost associated with each terrain type
  SET terrainAccessibility // determine which terrain types are accessible
  SET prizeLocation // determine location for prize
  
  SET navigationPathInvalid = FALSE
  SET terrainSpecialistPathInvalid = FALSE
  
  INITIALIZE finiteStateMachine1, finiteStateMachine2
  INITIALIZE pathfindingSystem // A* based pathfindingSystem
  
  WHILE GAME IS RUNNING AND winner IS NOT SET DO
  
    // input handling
    
    IF terrainType ENABLED or DISABLED THEN
      SET terrainAccessibility
      SET navigationPathInvalid = TRUE
      SET terrainSpecialistPathInvalid = TRUE
    ENDIF
    
    IF prizeLocation changed by player THEN
      UPDATE prizeLocation
      SET navigationPathInvalid = TRUE
      SET terrainSpecialistPathInvalid = TRUE
    ENDIF
    
    // update loop
    
    FOREACH agent IN GAME DO
      EVALUATE associatedFSM
      EVALUATE currentState OF associatedFSM
      EXECUTE behaviour associated with currentState
      
      // navigator
      IF agent == "Navigator" THEN
        IF destination CHANGES OR path IS INVALID OR navigationPathInvalid == TRUE THEN
          CALCULATE shortestPathAvailable USING A*
          SET navigationPathInvalid = FALSE
        ENDIF
        
        IF path IS valid THEN
          MOVE agent along path
        ENDIF
        
        IF prize is reached THEN
          SET winner = "Navigator"
        ENDIF
      ENDIF
      
      // saboteur
      IF agent == "Saboteur" THEN
        IF sabotageCooldown expires THEN
          SELECT randomEligibleTile FROM availableTiles
          	
          IF blocking randomEligibleTile PRESERVES a validRoute FOR BOTH navigation agents THEN
            SET tempBlockedTile = randomEligibleTile
            SET terrainAccessibility OF tempBlockedTile = INACCESSIBLE
            SET tempBlockedTileDuration
            
            SET navigationPathInvalid = TRUE
            SET terrainSpecialistPathInvalid = TRUE
            
          ENDIF
          
          RESET sabotageCooldown
        ENDIF

        IF tempBlockedTileDuration EXPIRES THEN
          RESTORE previousTerrainAccessibility OF tempBlockedTile
          SET tempBlockedTile = NONE
          SET navigationPathInvalid = TRUE // ensures agents recalculate paths after blocked tile duration lifts
          SET terrainSpecialistPathInvalid = TRUE // ensures agents recalculate paths after blocked tile duration lifts
        ENDIF

      ENDIF
      
      // terrain specialist
      IF agent == "Terrain Specialist" THEN
        IF destination CHANGES OR path IS INVALID OR terrainSpecialistPathInvalid == TRUE THEN
          CALCULATE lowestCostPath USING weighted A* // use terrain movement cost when calculating path
          SET terrainSpecialistPathInvalid = FALSE
        ENDIF
        
        IF path IS valid THEN
          MOVE agent along path
        ENDIF
        
        IF prizeLocationReached THEN
          SET winner = "Terrain Specialist"
        ENDIF
      ENDIF
    ENDFOR
    
    // output
    
    UPDATE agentPositions
    UPDATE terrainTile
    UPDATE tempBlockedTile
    
    IF pathVisualization ENABLED THEN
      DISPLAY calculatedNavigationPaths
    ENDIF
    
    DISPLAY winner
  ENDWHILE
END
```

#### AI Rules

| Rule | Inputs | Condition | Output | Priority|
| - | - | - | - | - |
| Rule 1 | Agent position; prize position | Neither navigator nor terrain specialist have reached the prize yet. | Navigate towards the prize. | 7 |
| Rule 2 | Current path; tile accessibility | Next tile in planned path is blocked. | Recalculate A* path. | 2 |
| Rule 3 | Grid tiles; randomized selection | Saboteur’s sabotage timer expires. | Select and block a *valid* tile. | 5 |
| Rule 4 | Terrain type; movement cost | Terrain specialist compares total movement costs before selecting a route. | Prefer the route that has a lower cost. | 6 |
| Rule 5 | Agent position; prize position | Agent reaches the prize. | Declare the winner. | 1 |
| Rule 6 | Prize position; current path | Prize is relocated. | Recalculate A* path. | 3 |
| Rule 7 | Terrain accessibility | Player disables a terrain type. | Update grid and invalidate the affected terrain tiles. | 4 |

#### Finite State Machine 1

##### FSM Purpose and Integration

| Field | Response |
| - | - |
| Agent or System Controlled | Agent (navigation agent and terrain specialist agents) |
| FSM Purpose | Controls the navigation of both agents and determines what an agent is currently doing: calculating/recalculating a path, following a path, or if the agent has reached the prize. |
| Connection to Main Loop / Agent Logic | The FSM receives information about the agents’ position, current path, tile accessibility, and terrain movement costs. <BR><BR> The current state determines whether an A* calculation should be made, if the AI should follow an existing path, or stop moving. |

##### State Table

| State | Purpose / Behaviour | Movement Related? | Information Used | Resulting Action |
| - | - | - | - | - |
| State 1 (Idle) | Waits for valid destination/navigation request. | No | Agent position; prize position | Wait until there is a navigation target available. |
| State 2 (Calculate Path) | Requests path from the A* pathfinding system. | No | Agent position; prize position; grid accessibility; terrain costs | Calculate and store a valid path. |
| State 3 (Following Path) | Moves along the calculated path towards the prize. | Yes | Current path; agent position; next tile position | Move towards the *next tile*. |
| State 4 (Recalculate Path) | Responds to changes that *invalidate the **current route***. | No | Current path; tile accessibility; updated prize position | Request a new A* action. |
| State 5 (Goal Reached) | Indicates that the agent has reached the prize. | Yes | Agent position; prize position | Stops movement and registers the agent as the winner. |

##### Transition Table

| From State | Game-State Condition | To State | Resulting Change |
| - | - | - | - |
| Idle | Valid prize destination is available. | Calculate Path | Begin calculating route to prize. |
| Calculate Path | Valid path has been *successfully calculated*. | Following Path | Store path and begin movement. |
| Following Path | Next tile becomes inaccessible, or the position of the prize is updated. | Recalculate Path | Stop following invalid path, and request new route. |
| Recalculate Path | A new valid path is calculated. | Following Path | Store updated path and resume movement. |
| Following Path | The agent and prize positions match. | Goal Reached | Stop movement and declare the agent the winner. |

##### FSM Flowchart

![FSM 1 Flowchart](FSM_1_Flowchart.png)

##### Integration Explanation

```
FSM 1 controls the navigation behaviour of both agents (navigator and terrain specialist), and although they use the same states, their A* configurations differ slightly. The navigator uses regular A* with equal movement costs to find the route that has the fewest steps, while the terrain specialist uses weighted A* to check for movement costs specific to each terrain type to find the lowest total movement cost.

During the main gameplay loop, the FSM is evaluated and determines when an agent should choose to recalculate a path or move along an existing path.

If the player changes the accessibility of terrain, a tile is blocked by the saboteur, or the prize is relocated, the agents are required to recalculate their paths.

When the Calculate Path or Recalculate Path states are entered, A* is called. For the agent to transition into the Following Path state, there must be an available, valid path. The Goal Reached state happens only once an agent reaches the prize.
```

#### Finite State Machine 2

##### FSM Purpose and Integration

| Field | Response |
| - | - |
| Agent or System Controlled | Agent (saboteur) |
| FSM Purpose | Controls the environmental disruption of the saboteur. When an agent evaluates the grid, the saboteur selects a random tile and blocks it. <BR><BR> The saboteur doesn’t navigate towards the prize, as its only goal is to make it harder for the other two agents to get to the prize. |
| Connection to Main Loop / Agent Logic | During the update in the main game loop, the FSM receives grid information, including tile accessibility, the position of the prize, eligible sabotage target tiles, and a sabotage cooldown. <BR><BR> The current state of the saboteur determines whether a tile is accessible, blocked, or restored (if previously blocked). |

##### State Table

| State | Purpose / Behaviour | Movement Related? | Information Used | Resulting Action |
| - | - | - | - | - |
| State 1 (Evaluate Grid) | Checks the environment for all the eligible tiles that can be blocked off. | No | Grid accessibility; occupied tiles; prize position; available routes | Identify any eligible tiles for tile blocking. |
| State 2 (Select Tile) | Randomly selects one of the available tiles to sabotage. | No | Eligible tile positions; tile accessibility | Select a valid tile at random. |
| State 3 (Sabotage Tile) | Temporarily blocks the tile with the intention of disrupting the other agents. | No | Selected tile; current tile accessibility, cooldown duration | Change selected tile to inaccessible and ensure any tile that was affected has a new valid path. |
| State 4 (Cooldown) | Waits for the sabotage cooldown to expire while tracking the temporary block duration. <BR><BR> Also restores the previously blocked tile as soon as its temporarily blocked tile duration expires. | No | Sabotage timer, blocked tile, cooldown duration | Restore temporarily blocked tile once duration expires and wait for the sabotage cooldown to expire before attempting another sabotage. |

##### Transition Table

| From State | Game-State Condition | To State | Resulting Change |
| - | - | - | - |
| Evaluate Grid | At least one eligible tile is available. If there are no available tiles, the saboteur remains in the Evaluate Grid state until there is an available tile. | Select Tile | Begin selecting random sabotage target. |
| Select Tile | A valid tile is selected and preserves available routes. | Sabotage Tile | Temporarily block selected tile. |
| Sabotage Tile | Tile has become successfully blocked. | Cooldown | Start sabotage cooldown timer. |
| Cooldown | Both the sabotage cooldown and temporarily block duration have expired. | Evaluate Grid | Restore the blocked tile once its temporary duration has expired, and once sabotage cooldown has expired, evaluate grid again. |

##### FSM Flowchart

![FSM 2 Flowchart](FSM_2_Flowchart.png)

##### Integration Explanation

```
FSM 2 controls the saboteur’s behaviour separate from the other two agents. Unlike the other two agents, A* isn’t used to reach the prize. The primary objective of the agent is to disrupt the other two agents via temporary changes to the available tiles.

Eligible tiles are identified and can only be blocked if they won’t eliminate all valid routes to the prize. Out of the available tiles, one is selected at random and blocked off temporarily.

Once a tile is blocked, the cooldown for the saboteur starts. Once both the cooldown and the duration of the temporary tile block expire, the tiles are enabled again, and the FSM returns to the evaluate grid state.

All actions made by the saboteur directly affect the other agents’ navigation paths, resulting in the need for new calculations.
```

#### Systems and Time Estimate Summary

| System | Purpose | Core | Estimated Total Time | Dependency |
| - | - | - | - | - |
| Agents |Implements three distinct AI agents: Shortest-path Navigator; Environmental sabotage; and terrain-aware navigation. | Core | 3 hrs 45 mins | A* Pathfinding; Scene / Environment |
| FSM System | Implements two FSMs that control the navigating agents’ shared lifecycle, and the saboteur’s behaviour. | Core | ~4 hrs 20 mins | Agents |
| A* Pathfinding | Calculates the shortest and terrain-weighted paths while consistently responding to any changes regarding the tile accessibility and prize position. | Core | 3 hrs 45 mins | Scene / Environment |
| Scene / Environment | Creates the grid, terrain types, starting positions, prize, and player interaction systems. | Core | 6 hrs | N/A |
| Additional System | Displays the calculated path to properly observe the navigation of the two agents. | Optional | 1 hr 40 mins | A* Pathfinding |
| Additional System | Displays the winning agent and basic navigation statistics. | Optional | 1 hr 40 mins | Agents |

##### Definitions of Done

| System | Definition of Done |
| - | - |
| Agents | All three agents operate within the same environment and demonstrate their distinct behaviours. <BR><BR> Both navigation agents (navigator and terrain specialist) can reach the prize, and the saboteur can block any **eligible** tiles. |
| FSM System | Both FSMs function correctly and contain a minimum of 4 states each. <BR><BR> Transitions between states are based on in-game conditions, with each FSM successfully controlling its assigned agents’ behaviours. |
| A* Pathfinding | The navigator finds the shortest available route, while the terrain specialist finds the lowest costing route, based on the terrain movement costs. <BR><BR> Both agents avoid inaccessible tiles and recalculate paths when their path becomes invalid or tiles are updated. |
| Scene / Environment | An 8x8 grid with different terrain types, agent starting positions, and prize location is generated. <BR><BR> Player UI can control the terrain accessibility and is able to relocate the prize - with both relevant agents responding accordingly. |

#### Project-Management Evidence

| Field | Response |
| - | - |
| Tool Used | The tool used will be **Notion Databases**. Each task has an estimated completion time and date, and allows for progress to be monitored throughout development. |
| Export or Screenshot File Name | `CompetitiveTerrainMaze_PM.png` |
| Accessible Link* | https://r-cardozo.notion.site/gmpr2010-project-management |

*Please note the link can be found various times throughout the document*

##### Export Preview
![Competitive Terrain Maze Project Management](CompetitiveTerrainMaze_PM.png)

[>> Part 1 PM <<](
https://r-cardozo.notion.site/gmpr2010-project-management)

*Original Project Management Tool, kept unchanged (aside from change in title name `GMPR2010 Project Management -> Part 1: GMPR2010 Project Management`).*

[>> Part 2 PM <<](https://r-cardozo.notion.site/gmpr2010-project-management-p2)

*Same Project Management Tool, but copied over to adjust `Time Estimate -> Time Taken`, and `Due Date -> Date`, and update necessary times & estimates.*

</details>