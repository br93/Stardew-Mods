using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;
using StardewValley;

namespace JunimoNonogram.Screen;

/// <summary>What is held down at a moment, by the real devices.</summary>
internal readonly struct InputSample
{
    public bool Up { get; init; }
    public bool Down { get; init; }
    public bool Left { get; init; }
    public bool Right { get; init; }

    /// <summary>The "contains" button of the keyboard or the gamepad.</summary>
    public bool Contains { get; init; }

    /// <summary>The "does not contain" button of the keyboard or the gamepad.</summary>
    public bool NotContains { get; init; }

    /// <summary>The Enter key or the Y button of the gamepad: the finish button.</summary>
    public bool Finish { get; init; }

    /// <summary>Esc, the menu key of the game or the B button of the gamepad.</summary>
    public bool Leave { get; init; }

    public bool MouseLeft { get; init; }
    public bool MouseRight { get; init; }

    // the keys and buttons only the list of Free Mode uses: a page up or down, the start and the end of the list
    public bool PageUp { get; init; }
    public bool PageDown { get; init; }
    public bool Home { get; init; }
    public bool End { get; init; }

    /// <summary>The total turn of the mouse wheel; the screen looks at how much it changed since the last tick.</summary>
    public int Wheel { get; init; }
}

/// <summary>
/// Reads the real keyboard, gamepad and mouse, like the Moonlit Confections minigame does. The game can also send a key to
/// a minigame for a gamepad button (and a click for A and X), so the events of the game aren't used to move or mark: each
/// tick this reads what is really held and the minigame looks for the changes. It allocates nothing while playing.
/// </summary>
internal sealed class NonogramInput
{
    private readonly Keys[] upKeys;
    private readonly Keys[] downKeys;
    private readonly Keys[] leftKeys;
    private readonly Keys[] rightKeys;
    private readonly Keys[] containsKeys;
    private readonly Keys[] notContainsKeys;
    private readonly Keys[] leaveKeys;

    /// <summary>Works out which keys each button has, from the options of the game, once.</summary>
    public NonogramInput()
    {
        this.upKeys = KeysOf(Game1.options.moveUpButton, Keys.Up);
        this.downKeys = KeysOf(Game1.options.moveDownButton, Keys.Down);
        this.leftKeys = KeysOf(Game1.options.moveLeftButton, Keys.Left);
        this.rightKeys = KeysOf(Game1.options.moveRightButton, Keys.Right);
        this.containsKeys = KeysOf(Game1.options.useToolButton);
        this.notContainsKeys = KeysOf(Game1.options.actionButton);
        this.leaveKeys = KeysOf(Game1.options.menuButton, Keys.Escape);
    }

    public InputSample Sample()
    {
        KeyboardState keys = Game1.input.GetKeyboardState();
        GamePadState pad = Game1.input.GetGamePadState();
        MouseState mouse = Mouse.GetState();

        return new InputSample
        {
            Up = AnyDown(keys, this.upKeys) || pad.IsButtonDown(Buttons.DPadUp) || pad.IsButtonDown(Buttons.LeftThumbstickUp),
            Down = AnyDown(keys, this.downKeys) || pad.IsButtonDown(Buttons.DPadDown) || pad.IsButtonDown(Buttons.LeftThumbstickDown),
            Left = AnyDown(keys, this.leftKeys) || pad.IsButtonDown(Buttons.DPadLeft) || pad.IsButtonDown(Buttons.LeftThumbstickLeft),
            Right = AnyDown(keys, this.rightKeys) || pad.IsButtonDown(Buttons.DPadRight) || pad.IsButtonDown(Buttons.LeftThumbstickRight),
            Contains = AnyDown(keys, this.containsKeys) || pad.IsButtonDown(Buttons.X),
            NotContains = AnyDown(keys, this.notContainsKeys) || pad.IsButtonDown(Buttons.A),
            Finish = keys.IsKeyDown(Keys.Enter) || pad.IsButtonDown(Buttons.Y),
            Leave = AnyDown(keys, this.leaveKeys) || pad.IsButtonDown(Buttons.B),
            MouseLeft = mouse.LeftButton == ButtonState.Pressed,
            MouseRight = mouse.RightButton == ButtonState.Pressed,
            PageUp = keys.IsKeyDown(Keys.PageUp) || pad.IsButtonDown(Buttons.LeftShoulder),
            PageDown = keys.IsKeyDown(Keys.PageDown) || pad.IsButtonDown(Buttons.RightShoulder),
            Home = keys.IsKeyDown(Keys.Home) || pad.IsButtonDown(Buttons.LeftTrigger),
            End = keys.IsKeyDown(Keys.End) || pad.IsButtonDown(Buttons.RightTrigger),
            Wheel = mouse.ScrollWheelValue
        };
    }

    private static bool AnyDown(KeyboardState state, Keys[] keys)
    {
        for (int i = 0; i < keys.Length; i++)
        {
            if (state.IsKeyDown(keys[i]))
                return true;
        }

        return false;
    }

    /// <summary>The keys the game has for a button, plus some fixed ones.</summary>
    private static Keys[] KeysOf(InputButton[] button, params Keys[] extra)
    {
        var found = new List<Keys>(extra);
        foreach (Keys key in Enum.GetValues(typeof(Keys)))
        {
            if (key != Keys.None && !found.Contains(key) && Game1.options.doesInputListContain(button, key))
                found.Add(key);
        }

        return found.ToArray();
    }
}
