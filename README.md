# Sudoku Generator & Solver (C#)

A console-based classic 9×9 **Sudoku generator and solver** implemented in **C#** using recursive backtracking.

## Features

- Generates a complete random valid 9×9 Sudoku board using randomized backtracking (`Fisher–Yates` shuffle)
- Removes up to 30 cells while **guaranteeing a unique solution** (`CountSolutions` stops early as soon as `>= 2` solutions are found)
- Solves the generated puzzle using recursive backtracking
- Validates row, column, and 3×3 subgrid rules (`isValid`, `IsBoardValid`)
- Prints formatted 9×9 boards directly in the console

## Tech Stack

- **Language:** C# (.NET Console App)
- **Algorithms:** Recursion, Backtracking, Fisher–Yates Shuffle

## How to Run

```bash
dotnet run
```
