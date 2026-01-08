MITICAX - Mystical Creatures Battle System

University project - A Windows Forms battle system developed in C# where players collect mystical creatures, form teams, and compete in turn-based battles.

Features

- Creature registration with types (Water, Earth, Air, Fire) and power levels (1-5)
- Player management with crystal currency and ranking system
- Creature inventory and purchasing system
- Team formation (3 creatures per team)
- Automatic 3-round battle system
- Battle statistics and Top 10 leaderboard

How to Run

Requirements
- Visual Studio 2019 or later
- .NET Framework 4.7.2 or higher
- Windows OS

 Steps
1. Open `ProyectoMITICAX.sln` in Visual Studio
2. Build the solution (Ctrl+Shift+B)
3. Run the application (F5)

Game Mechanics

Creatures
- Types: Water, Earth, Air, Fire
- Levels: 1 (Beginner) to 5 (Master)
- Cost ranges based on level (100-1200+ crystals)
- Stats: Power and Resistance

Players
- Start with 100 crystals
- Earn crystals by winning battles (10 per round, 30 per battle)
- Ranking: Novice → Student (5 wins) → Master (10 wins) → Supreme (20 wins)

Battles
- 3 rounds per battle
- Winner determined by 2 out of 3 rounds
- Winning creatures gain +5 Power permanently

 Data Storage

In-memory arrays with the following capacity:
- Creatures: 20 max
- Players: 20 max  
- Teams: 40 max
- Battles: 50 max

Project Structure

3-Layer Architecture:
- **Entidades** - Entity classes (data models)
- **AccesoDatos** - Data access layer
- **LogicaNegocio** - Business logic layer
- **Presentacion** - Windows Forms UI
