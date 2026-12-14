

namespace JunimoNonogram.Puzzle;

/// <summary>
/// The cursor and the marking of a puzzle, with no code of the game, so it can be tested alone. The mouse, the keyboard
/// and the gamepad all use the same cursor. A mark button which is held paints every cell the cursor passes over.
/// It allocates nothing.
/// </summary>
internal sealed class PuzzleController
{
    private readonly NonogramPuzzle puzzle;

    // the mark whose button is held (Empty when none is), and what the cells passed over become
    private CellState heldMark = CellState.Empty;
    private CellState paintTo = CellState.Empty;

    /// <summary>The selected cell. It starts at the top left cell.</summary>
    public int CursorX { get; private set; }

    public int CursorY { get; private set; }

    public PuzzleController(NonogramPuzzle puzzle)
    {
        this.puzzle = puzzle;
    }

    /// <summary>Moves the cursor to a cell. It does nothing if the cell is outside the grid or is the one already selected. Returns whether it moved.</summary>
    public bool MoveCursorTo(int x, int y)
    {
        if (x < 0 || y < 0 || x >= this.puzzle.Width || y >= this.puzzle.Height)
            return false;

        if (x == this.CursorX && y == this.CursorY)
            return false;

        this.CursorX = x;
        this.CursorY = y;
        if (this.heldMark != CellState.Empty)
            this.Paint();

        return true;
    }

    /// <summary>Moves the cursor by a step. It stops at the edges of the grid. Returns whether it moved.</summary>
    public bool MoveCursorBy(int dx, int dy)
    {
        return this.MoveCursorTo(this.CursorX + dx, this.CursorY + dy);
    }

    /// <summary>
    /// A mark button was pressed. On a cell which already has this mark, it clears the cell, and dragging clears the
    /// cells which have this mark. On any other cell it sets the mark (replacing the other mark), and dragging does the same.
    /// </summary>
    public void BeginMark(CellState mark)
    {
        this.heldMark = mark;
        this.paintTo = this.puzzle.GetCell(this.CursorX, this.CursorY) == mark ? CellState.Empty : mark;
        this.Paint();
    }

    /// <summary>A mark button was released. It only stops the painting if it is the one being held.</summary>
    public void EndMark(CellState mark)
    {
        if (this.heldMark == mark)
            this.heldMark = CellState.Empty;
    }

    private void Paint()
    {
        CellState current = this.puzzle.GetCell(this.CursorX, this.CursorY);
        if (this.paintTo == CellState.Empty)
        {
            // clearing only takes away the mark which was pressed, not the other one
            if (current == this.heldMark)
                this.puzzle.SetCell(this.CursorX, this.CursorY, CellState.Empty);
        }
        else if (current != this.paintTo)
        {
            this.puzzle.SetCell(this.CursorX, this.CursorY, this.paintTo);
        }
    }
}
