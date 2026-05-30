# EVADE THE BOXES - MONOGAME FINAL PROJECT

### Project Team
* Doğuş Gülay & Mert Kılıç

### Objective
The objective of the game is to control our player character using the keyboard to dodge enemy boxes constantly rushing from above and all directions. Players must survive as long as possible to achieve the highest score.

### Controls
* **Arrow Keys / WASD:** Move the player character.
* **ENTER:** Start the game from the Main Menu.
* **ESC:** Return to the Main Menu from the Game Over screen.

  
### Our Architecture & Project Details 
* We split the project into clean classes like **ScreenManager**, **SoundManager**, and **GameObject** to keep the code organized instead of putting everything into Game1.cs.
* **Note for Mac/OSX compilation:** Since MonoGame's Pipeline tool (MGCB) gave us font build errors on macOS, we handled the state management using **Color Coding** to avoid bugs:
  - **Dark Red Screen:** Main Menu (Press ENTER to start the game).
  - **Active Game Screen:** The main gameplay loop where you dodge the boxes.
  - **Black Screen:** Game Over screen (Press ESC to go back to the menu).
