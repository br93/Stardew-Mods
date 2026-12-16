using System;
using System.Collections.Generic;
using JunimoNonogram.Pool;

namespace JunimoNonogram.Run;

/// <summary>One line of the list of Free Mode: the title of a level, or a puzzle.</summary>
internal readonly record struct FreeRow(bool IsHeader, int Level, PoolEntry? Entry);

/// <summary>
/// The lines of the list of Free Mode and where the player is in it: which line is chosen and which is the first one shown. It knows
/// nothing of the screen except how many lines fit, so it is checked by <c>nonogram_test</c>.
/// </summary>
internal sealed class FreeListState
{
    public FreeListState(FreeRow[] rows)
    {
        this.Rows = rows;
        this.Selected = Math.Max(0, this.Snap(0, 1));
        this.EnsureVisible();
    }

    public FreeRow[] Rows { get; }

    /// <summary>The line which is chosen (always a puzzle, never a title of a level).</summary>
    public int Selected { get; private set; }

    /// <summary>The first line shown.</summary>
    public int Top { get; private set; }

    /// <summary>How many lines fit on the screen.</summary>
    public int Visible { get; private set; } = 10;

    /// <summary>The lines of the list: for each level from 1 to 6 its title and its puzzles, by name. Puzzles of other levels are left out.</summary>
    public static FreeRow[] BuildRows(IReadOnlyList<PoolEntry> entries)
    {
        var rows = new List<FreeRow>(entries.Count + PuzzlePool.Levels);
        for (int level = 1; level <= PuzzlePool.Levels; level++)
        {
            var ofLevel = new List<PoolEntry>();
            foreach (PoolEntry entry in entries)
            {
                if (entry.Level == level)
                    ofLevel.Add(entry);
            }

            if (ofLevel.Count == 0)
                continue;

            ofLevel.Sort(CompareByName);
            rows.Add(new FreeRow(true, level, null));
            foreach (PoolEntry entry in ofLevel)
                rows.Add(new FreeRow(false, level, entry));
        }

        return rows.ToArray();
    }

    /// <summary>The order inside a level: by name, ignoring the case, and by id when two names are the same.</summary>
    public static int CompareByName(PoolEntry a, PoolEntry b)
    {
        int byName = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        return byName != 0 ? byName : string.CompareOrdinal(a.Source, b.Source);
    }

    /// <summary>The puzzle which is first in the list (a level 1 puzzle, the one the test command leaves unmarked), or null if the list has none.</summary>
    public static PoolEntry? FirstPuzzle(FreeRow[] rows)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            if (!rows[i].IsHeader)
                return rows[i].Entry;
        }

        return null;
    }

    /// <summary>Tells how many lines fit now (the window changed) and keeps the chosen line in view.</summary>
    public void SetVisible(int count)
    {
        this.Visible = Math.Max(1, count);
        this.EnsureVisible();
    }

    /// <summary>True if the list has at least one puzzle (the tab "To do" has none when everything was solved).</summary>
    public bool HasPuzzles => this.Snap(0, 1) >= 0;

    /// <summary>
    /// Puts the chosen line on the first puzzle which is not before this one (by level, then by name): the puzzle itself if it is still in the list, or
    /// the next one if it left (it was solved), or the last puzzle if none comes after. The chosen line is kept at the same place of the screen.
    /// </summary>
    public void Restore(PoolEntry near, int screenOffset)
    {
        if (this.Rows.Length == 0)
            return;

        int index = -1;
        for (int i = 0; i < this.Rows.Length; i++)
        {
            FreeRow row = this.Rows[i];
            if (row.IsHeader)
                continue;

            if (row.Level > near.Level || (row.Level == near.Level && CompareByName(row.Entry!, near) >= 0))
            {
                index = i;
                break;
            }
        }

        this.Selected = index >= 0 ? index : this.Snap(this.Rows.Length - 1, -1);
        this.Top = this.ClampTop(this.Selected - Math.Max(0, Math.Min(this.Visible - 1, screenOffset)));
        this.EnsureVisible();
    }

    /// <summary>One puzzle up (-1) or down (1), skipping the titles. Returns false at the ends.</summary>
    public bool Move(int direction)
    {
        int index = this.Selected + direction;
        while (index >= 0 && index < this.Rows.Length && this.Rows[index].IsHeader)
            index += direction;

        if (index < 0 || index >= this.Rows.Length)
            return false;

        this.Selected = index;
        this.EnsureVisible();
        return true;
    }

    /// <summary>A page up (-1) or down (1).</summary>
    public void Page(int direction)
    {
        if (this.Rows.Length == 0)
            return;

        int target = Math.Max(0, Math.Min(this.Rows.Length - 1, this.Selected + direction * this.Visible));
        this.Selected = this.Snap(target, direction);
        this.EnsureVisible();
    }

    public void Home()
    {
        if (this.Rows.Length == 0)
            return;

        this.Selected = this.Snap(0, 1);
        this.EnsureVisible();
    }

    public void End()
    {
        if (this.Rows.Length == 0)
            return;

        this.Selected = this.Snap(this.Rows.Length - 1, -1);
        this.EnsureVisible();
    }

    /// <summary>Moves what is shown by some lines (the mouse wheel, the bar), and brings the chosen line inside if it was left out.</summary>
    public void Scroll(int lines)
    {
        this.Top = this.ClampTop(this.Top + lines);
        this.KeepSelectedInside();
    }

    /// <summary>Puts the first line shown where the scroll bar says: 0 is the start of the list, 1 is the end.</summary>
    public void SetTopFromFraction(float fraction)
    {
        int last = this.MaxTop;
        this.Top = this.ClampTop((int)Math.Round(Math.Max(0f, Math.Min(1f, fraction)) * last));
        this.KeepSelectedInside();
    }

    /// <summary>Chooses the line which is at this place of the screen (0 is the first shown). A title or an empty place does nothing. Returns true if a puzzle was chosen.</summary>
    public bool SelectShown(int shownIndex)
    {
        int index = this.Top + shownIndex;
        if (shownIndex < 0 || shownIndex >= this.Visible || index >= this.Rows.Length || this.Rows[index].IsHeader)
            return false;

        this.Selected = index;
        return true;
    }

    public int MaxTop => Math.Max(0, this.Rows.Length - this.Visible);

    private int ClampTop(int top) => Math.Max(0, Math.Min(this.MaxTop, top));

    private void EnsureVisible()
    {
        if (this.Selected < this.Top)
        {
            this.Top = this.Selected;

            // the title of the level goes with its first puzzle
            if (this.Top > 0 && this.Rows[this.Top - 1].IsHeader && this.Visible > 1)
                this.Top--;
        }
        else if (this.Selected >= this.Top + this.Visible)
        {
            this.Top = this.Selected - this.Visible + 1;
        }

        this.Top = this.ClampTop(this.Top);
    }

    private void KeepSelectedInside()
    {
        if (this.Selected < this.Top)
            this.Selected = this.Snap(this.Top, 1);
        else if (this.Selected >= this.Top + this.Visible)
            this.Selected = this.Snap(this.Top + this.Visible - 1, -1);
    }

    /// <summary>The nearest puzzle from this line, looking first in the direction given and then the other way. -1 if the list has no puzzle.</summary>
    private int Snap(int index, int direction)
    {
        if (this.Rows.Length == 0)
            return -1;

        index = Math.Max(0, Math.Min(this.Rows.Length - 1, index));
        for (int i = index; i >= 0 && i < this.Rows.Length; i += direction)
        {
            if (!this.Rows[i].IsHeader)
                return i;
        }

        for (int i = index; i >= 0 && i < this.Rows.Length; i -= direction)
        {
            if (!this.Rows[i].IsHeader)
                return i;
        }

        return -1;
    }
}
