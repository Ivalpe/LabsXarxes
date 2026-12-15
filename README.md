# CATastrophic Line

## GitHub

https://github.com/Ivalpe/LabsXarxes/tree/main

## Description

CATastrophic Line is a multiclient network game, in which players are challenged to complete cable puzzles together, with each player having an assigned color and only capable of interacting with the puzzle tiles of their color. Built with UDP communication, the project includes a lobby with a synchronized chat before entering the game.

Clients can enter a server IP and custom display name to join the lobby room. The server dynamically updates connected player lists across all clients, assigns each user a color for gameplay and relays chat lines. The room's host may trigger the start of the game where all players can move, jump (handled by UDP) and interact with the puzzle board to play (handled by TCP).

## Functionalities



### Chat Room

* In the waiting room, users are able to send chat messages that all users receive in the format "\[username]: chat message" using TCP

### Gameplay

#### Player Movement

* Player movement is handled by the users sending their inputs (horizontal and vertical axis, yaw rotation and a boolean for jumping)
* Using the received information, the server handles updating the player' positions
* This is helpful to avoid exploiting the system to cheat, since the server handles all the calculations and sets the players' position
* Additionally, we found it to be more of a standard in multiplayer games to send inputs and not direct states or coordinates

#### Object Movement

* **Client-controlled -> Puzzle tiles**

  * Players can interact with the board by clicking on lit up puzzle tiles matching their color, which rotates them 90º clockwise
  * The change is notified to the server, which changes the server board, and then it notifies all users so they update their own 

* **Server-controlled -> Door Timer, Microchips**

  * The server itself moves a door within the game scene, slowly closing it as a built in timer to add time pressure to complete the puzzle
  * All players see the door movement simultaneously
  * Microchips have a 10% chance of spawning upon the player rotating a tile, and are set to follow the player's paw position when pressing E to grab.




### Changes from Previous Iteration



### Bonus Implementations



## Known Bugs



## Low Latency & Reliability

* **Keeping lag low:** frequent data (player input, world positions, door state) is sent over UDP in small binary packets (`BinaryWriter` + 1-byte `MsgType`). A lost packet is simply replaced by the next one, so we never wait for retransmissions.
* **Making sure important messages arrive:** lobby data, player IDs, the generated board, tile rotations and win/lose screens are sent over TCP, which guarantees delivery and order.

  * Tile rotations are sent to the server as commands (not object rotations, so it's much computationally cheaper). The server applies them and broadcasts the result, so all clients share the same board.

## Instructions

* Alongside this README, there's two accompanying folders: CATasthropheLineBuild
* To run locally on the same device, run both executables before connecting to the server
* To run on separate devices:

  * On the host device, use the console to run "ipconfig" to gain the ip
  * Type that ip into the other device(s) before connecting to the server

* Gameplay

  * **Movement:** WASD
  * **Grab**: E
  * **Jumping:** Space Bar
  * Simply interact with the pipe tiles by hovering the cursor to highlight them, and clicking with the Left Mouse Button to rotate them.

    * Remember! You can only interact with the tiles of the color you were assigned

* Debug Controls (Host only!):
  * **1**: automatically starts the game
  * **2**: forces a win
  * **3**: forces a defeat

* To open the Unity Project:

  * Open the folder Lab2 from Unity
  * Unity version: 6000.3.16f1
  * The main gameplay scene is located in 0.Main -> Scenes -> Client\_GameScene
  * Other relevant scenes (all located inside 0.Main -> Scenes)

    * Server -> the main server scene
    * Client\_WaitingRoom -> client waiting room which displays the chat and user list (the first visible scene when executing the ClientBuild)


## Team & Tasks

* Iván Álvarez - [Ivalpe](https://github.com/Ivalpe)
  * 

* Lara Guevara - [LaraGuevara](https://github.com/LaraGuevara):
  * Main Menu


* Bernat Loza - [BerniF0x](https://github.com/BerniF0x)
  * 
  
* Maria Besora - [mariabeo](https://github.com/mariabeo)
  * Room Decoration and Lighting
  * Debbugging

* Kai Caire - [KaiCaire](https://github.com/KaiCaire)
  * 

* Jana Puig - [JanaPuig](https://github.com/JanaPuig)

  * Joined Lab 8 impelentations

