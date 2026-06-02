# Data-Driven Blockers for Zen Tiles

A Unity implementation of a configurable, data-driven blocker system for a Mahjong-style tile game.

The project demonstrates how gameplay mechanics can be built through composition rather than inheritance by defining blocker behavior using ScriptableObjects.

## Overview

In traditional game architectures, every blocker type usually requires a dedicated script.

This project introduces a generic blocker framework where a blocker is assembled from independent data assets:

- Trigger
- State
- Condition
- Effect
- Visual

This allows designers to create new blocker types without writing new code.

## Architecture

### Board Event System

The board broadcasts gameplay events whenever tiles are clicked or removed.

Supported events:

- TileClicked
- TileRemoved

Blockers subscribe to these events and react according to their configured rules.

### Generic Blocker Pipeline

Every blocker follows the same processing flow:

```
Board Event
    ↓
Trigger Check
    ↓
State Update
    ↓
Condition Check
    ↓
Effect Execution
    ↓
Visual Update
```

### Core Components

#### Trigger

Determines whether a board event should be processed.

Examples:

- Any tile clicked
- Neighbor tile removed
- Specific tile removed

#### State

Stores runtime progress for a blocker.

Examples:

- Counter of removed tiles
- Number of clicks
- Collected objectives

#### Condition

Determines when the blocker's objective has been satisfied.

Examples:

- Counter reaches 3
- Required neighbor removed
- Target tile uncovered

#### Effect

Executes the blocker outcome.

Examples:

- Unblock tile
- Remove blocker
- Trigger chain reaction

#### Visual

Updates the blocker's appearance based on its current state.

Examples:

- Progress indicators
- Different sprites
- Visual feedback

## Features

- Data-driven blocker creation
- Event-based architecture
- Runtime blocker state tracking
- Modular ScriptableObject design
- Automatic tile availability calculation
- Tile coverage graph generation
- Visual state synchronization

## Example Blocker

A blocker that unlocks after three tiles are removed can be created by combining:

- Trigger: TileRemoved
- State: RemovalCounter
- Condition: Counter >= 3
- Effect: Unblock
- Visual: Progress Display

No new MonoBehaviour scripts are required.

## Technical Highlights

- Unity
- C#
- ScriptableObjects
- Event-driven gameplay
- Composition over inheritance
- Runtime state instances

## Project Structure

```
Board
├── Event Broadcasting
├── Coverage Graph Generation
└── Tile Availability Updates

Tile
├── Coverage Relationships
├── Availability Logic
└── Blocker Collection

GenericBlocker
├── Trigger
├── State
├── Condition
├── Effect
└── Visual
```

## Motivation

The goal of this project is to demonstrate scalable gameplay architecture where new content can be created through configuration rather than code changes.

This approach improves:

- Extensibility
- Maintainability
- Designer workflow
- Rapid prototyping

## Author

Yonatan Green

B.Sc. Computer Science, Hebrew University of Jerusalem
