# Meteor Rush

The player controls a spaceship, shoots enemies, avoids enemy bullets, and dodges meteor hazards.

## Gameplay

The goal is to survive as long as possible while destroying enemies and avoiding hazards.

The player can move around the screen and shoot upward at enemies. Enemies spawn and shoot back at the player. Meteors also spawn near the midline of the screen after a short delay and slowly move toward the player's position from their initial launch direction.

The game ends when the player loses all health from enemy bullets or gets hit by a meteor.

## Controls

- Move: Arrow Keys
- Shoot: Mouse Click

## Required Features Added

### Meteor Hazards

Meteor hazards were added to expand the base game. Meteors spawn near the midline/top half of the screen after a short delay. They slowly move toward the player's position based on where the player was when the meteor spawned.

If a meteor hits the player, the game immediately ends.

### Player Life System

The player has a life system that allows multiple enemy bullet hits before losing. Life is displayed using player icons on the screen.

Each time the player is hit by an enemy bullet, one life icon is removed. When all life icons are gone, the game ends.

### Score System

A score system was added using UI text. The score increases 100 points when the player destroys enemies.

### Game Over and Restart

When the player loses, a game over panel appears on the screen. After a short delay, the game automatically restarts.
