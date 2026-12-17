using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using JunimoNonogram.Run;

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
/// Reads the real keyboard, gamepad and mouse, like the Moonlit Confections minigame does. The keys and buttons of the four actions are the ones of
/// <see cref="Bindings"/>, which the "Change keys" screen can change. The game can also send a key to
/// a minigame for a gamepad button (and a click for A and X), so the events of the game aren't used to move or mark: each
/// tick this reads what is really held and the minigame looks for the changes. It allocates nothing while playing.
/// </summary>
internal sealed class NonogramInput
{
    private readonly Keys[] upKeys;
    private readonly Keys[] downKeys;
    private readonly Keys[] leftKeys;
    private readonly Keys[] rightKeys;

    /// <summary>The keys and buttons of the player for contains, does not contain, finish and leave.</summary>
    public KeyBindings Bindings { get; }

    /// <summary>Works out which keys each button has, from the options of the game and the choices of the player, once.</summary>
    public NonogramInput()
    {
        this.upKeys = KeyBindings.KeysOf(Game1.options.moveUpButton, Keys.Up);
        this.downKeys = KeyBindings.KeysOf(Game1.options.moveDownButton, Keys.Down);
        this.leftKeys = KeyBindings.KeysOf(Game1.options.moveLeftButton, Keys.Left);
        this.rightKeys = KeyBindings.KeysOf(Game1.options.moveRightButton, Keys.Right);
        this.Bindings = KeyBindings.ForPlayer(Game1.player);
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
            Contains = AnyDown(keys, this.Bindings.KeysFor(KeyAction.Contains)) || pad.IsButtonDown(this.Bindings.PadFor(KeyAction.Contains)),
            NotContains = AnyDown(keys, this.Bindings.KeysFor(KeyAction.NotContains)) || pad.IsButtonDown(this.Bindings.PadFor(KeyAction.NotContains)),
            Finish = AnyDown(keys, this.Bindings.KeysFor(KeyAction.Finish)) || pad.IsButtonDown(this.Bindings.PadFor(KeyAction.Finish)),
            Leave = keys.IsKeyDown(Keys.Escape) || AnyDown(keys, this.Bindings.KeysFor(KeyAction.Leave)) || pad.IsButtonDown(this.Bindings.PadFor(KeyAction.Leave)),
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
}
