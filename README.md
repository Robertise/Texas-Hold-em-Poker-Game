# Texas Hold'em Poker Game

A C# object-oriented poker game implementation with AI players and a graphical user interface built using SplashKit.

## Overview

This project demonstrates core object-oriented programming concepts through a functional Texas Hold'em poker game. Players can compete against AI opponents in a turn-based game with betting mechanics, hand evaluation, and showdown handling.

## Key Features

- **Interactive UI** - SplashKit-based graphical interface with card and avatar rendering
- **AI Players** - Intelligent AI opponents powered by **Mistral AI LLM** for natural decision-making based on game context
- **Game Mechanics** - Complete poker implementation including:
  - Blind management and betting rounds
  - Hand evaluation and ranking
  - Pot distribution and showdown handling
  - Player tracking and game state management
- **Clean Architecture** - Organized into logical modules (Cards, Hands, Betting, Players, UI)

## Tech Stack

- **Language**: C# (.NET 9.0)
- **UI Framework**: SplashKit SDK
- **AI**: Mistral AI LLM (via REST API for intelligent decision-making)
- **Dependencies**: Newtonsoft.Json (for JSON serialization with AI API)

## Project Structure

```
src/
├── Betting/          - Blind, pot, and betting management
├── Cards/            - Card and deck implementations
├── GameManagement/   - Game flow and controller
├── Hands/            - Hand evaluation and ranking
├── Interfaces/       - Core abstractions
├── Players/          - Player implementations (Human, AI)
├── SplashKitUI/      - Asset resources (cards, backgrounds, fonts)
├── UIDrawing/        - UI rendering components
└── Utilities/        - Game state and helpers
```
AI Decision-Making

The AI players use a **Large Language Model (LLM) approach** powered by Mistral AI:
- Game state (hand, community cards, pot, player chips) is formatted into a detailed poker prompt
- The prompt is sent to Mistral AI API for strategic analysis
- The LLM response is parsed to determine the AI's action (fold, check, call, raise)
- Each AI player has random thinking delays to simulate realistic behavior

This LLM-based approach enables AI players to make contextually intelligent decisions rather than following fixed rules.

## Documentation

📊 **Architecture Diagrams** - See `assets/` folder:
- `Poker Game Class Diagram.png` - Class structure and relationships
- `Sequence Diagram1.png` & `Sequence Diagram2.png` - Game flow sequences

📄 **Full Report** - See `document/Do Gia Huy - Texas Hold'em Poker Report.pdf` for detailed project documentation, design decisions, and AI
📄 **Full Report** - See `document/Do Gia Huy - Texas Hold'em Poker Report.pdf` for detailed project documentation, design decisions, and implementation details.

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- SplashKit SDK

### Build & Run
```bash
# Build the project
dotnet build src/PokerHandUIGame.sln

# Run the game
dotnet run --project src/PokerHandUIGame.csproj
```

## Author
Do Gia Huy - COS20007 Object Oriented Programming Assignment
