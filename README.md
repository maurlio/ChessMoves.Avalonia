> English | [Português](README.pt-BR.md)

# ChessMoves

A desktop app that shows where each chess piece can move on an empty board.

![ChessMoves main window](screenshots/main-window.png)

## Features

- All six pieces, in white or black
- Click any square to place the piece and highlight its moves
- Pawns move one square, or two from their starting rank

Captures, castling and en passant are out of scope.

## Tech stack

C#, .NET 10, Avalonia 12, CommunityToolkit.Mvvm and xUnit.

## Getting started

Tested on Ubuntu 26.04.

```bash
sudo apt install dotnet-sdk-10.0 libx11-6 libice6 libsm6 libfontconfig1
git clone https://github.com/maurlio/ChessMoves.Avalonia.git
cd ChessMoves.Avalonia
dotnet run --project src/ChessMoves.App
```

## Tests

```bash
dotnet test
```

## Project structure

```text
src/
  ChessMoves.Domain/   Board, pieces and movement rules
  ChessMoves.App/      Avalonia user interface (MVVM)
tests/                 Domain and view model tests
```

The domain has no UI dependencies. Squares are stored as a 64-bit bitboard, and all moves are precomputed at startup.

## License

Released under the MIT License. See the `LICENSE` file.
