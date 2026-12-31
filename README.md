<h1><b>Maze Game</b><br></h1>

This project is an updated version of a simple maze generator based on the <b>DFS (Depth-First Search)</b> algorithm, expanded into a small maze game.

<br>
<b><h2>Features</h2></b>
<ul>
  <li>Maze generation using <b>DFS</b> (Reveal and Rewind) - color change.</li>
  <li>Player name input with saving it in active session.</li>
  <li>Player and finish cells.</li>
  <li>Event cells that increase the player's score.</li>
  <li>Locked exit that unlocks only after all event cells have been collected.</li>
  <li>Escape path visualization using <b>BFS (Breadth-First Search)</b> and <b>A*</b> algorithms.</li>
  <li>Difficulty level (<b>Easy</b>, <b>Medium</b>, <b>Hard</b>) and game mode selection before jump into the game.</li>
  <li>Simple graphical User Interface.</li>
  <li>In-game background music (<b>NAudio</b>) with an <b>Options</b> menu featuring real-time volume control and mute toggle.</li>
  <li>Random teleport event for each difficulty level.</li>
  <li>Interactive <b>TOP 10 Scoreboard</b> built with custom <b>UserControl</b> rows, displaying rank, player name, completion time, and date — dynamically filtered by game mode and difficulty level.</li>
  <li>Working high-precision timer (<b>Stopwatch</b>) for each gameplay.</li>
  <li>Protection against the forbidden words.</li>
  <li>Random player name generator.</li>
  <li>Persistent player sessions saved and loaded via <b>JSON</b>.</li>
  <li>Option to select one of three available modes: <b>Speedrun</b>, <b>Map Reveal</b> or <b>Fog of War</b>.</li>
</ul>

<b><h2>Currently under development</h2></b>
<ul>
  <li>Further improvements and expansion of the <b>Game Rules</b> section.</li>
  <li>Further UI improvements - fullscreen clearance</li>
  <li>Improving <b>Fog of War</b> mode logic.</li>
  <li>Allowing objects to move independently of the grid within corridors.</li>
  <li>Possible local achievement system.</li>
  <li>Additional music tracks for <b>Speedrun</b> mode.</li>
  <li>Program documentation.</li>
  <li>Game instruction.</li>
</ul>

<h2>🎵 Original Soundtrack</h2>
<table>
  <thead>
    <tr>
      <th>Track Title</th>
      <th>In-Game Context</th>
      <th>Composer</th>
      <th>Tools / Format</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td><b>"Uncovered Mystery"</b></td>
      <td><i>Fog of War</i> Mode</td>
      <td><b>Magdalena Leśniewska</b></td>
      <td>MPC Beats</td>
    </tr>
    <tr>
      <td><b>"Discover the Truth"</b></td>
      <td><i>Map Reveal</i> Mode</td>
      <td><b>Magdalena Leśniewska</b></td>
      <td>MPC Beats</td>
    </tr>
    <tr>
      <td><b>"Project73"</b></td>
      <td>Main Menu</td>
      <td><b>Maksym Kulchytskyi</b></td>
      <td></td>
    </tr>
  </tbody>
</table>

<h1 align="center"><b>UI & Mechanics</b></h1>

<h2><b>Main Menu</b></h2>
<p align="center">
  <img src="Doc/Images/Main_menu.png" alt="Main Menu" width="65%"/>
</p>

<h2><b>Enter Name, Mode & Difficulty Level Selection</b></h2>
<p align="center">
  <img src="Doc/Images/Enter_Player_Name.png" alt="Enter Player Name" width="45%"/>
  <img src="Doc/Images/Mode_Selection.png" alt="Mode" width="45%"/>
  <img src="Doc/Images/Diff_lvls.png" alt="Mode" width="45%"/>
</p>

<h2><b>Modes</b></h2>
<p align="center">
  <img src="Doc/Images/Speedrun.png" alt="Enter Player Name" width="45%"/>
  <img src="Doc/Images/Map_reveal.png" alt="Mode" width="45%"/>
  <img src="Doc/Images/Fog_of_war.png" alt="Mode" width="45%"/>
</p>

<h2><b></b>Difficulty Levels</h2>
<p align="center">
  <img src="Doc/Images/Level_easy.png" alt="Easy" width="45%"/>
  <img src="Doc/Images/Level_medium.png" alt="Medium" width="45%"/>
  <img src="Doc/Images/Level_Hard.png" alt="Hard" width="45%"/>
</p>

<h2><b>Collecting Points</b></h2>
<p align="center">
  <img src="Doc/Images/Points_collected.png" alt="Collected Points" width="65%"/>
</p>

<h2>Pathfinding Visuals</h2>
<p align="center">
  <img src="Doc/Images/A-Star_BFS.png" alt="A* vs BFS" width="45%"/>
  <img src="Doc/Images/Reverse_path.png" alt="Reverse Path" width="45%"/>
</p>

<h2>Victory</h2>
<p align="center">
  <img src="Doc/Images/Maze_solved.png" alt="Maze Solved" width="65%"/>
</p>

<h2><b>AI Assistance</b></h2>
<p>
  Some parts of the code were developed with the assistance of <b>Claude Sonnet 5</b>.
  AI-generated suggestions were reviewed, adapted, and integrated into the project by the author.
</p>
