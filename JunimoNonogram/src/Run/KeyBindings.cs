using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;
using StardewValley;

namespace JunimoNonogram.Run;

/// <summary>The four actions whose keys and gamepad buttons the player can change.</summary>
internal enum KeyAction
{
    Contains = 0,
    NotContains = 1,
    Finish = 2,
    Leave = 3
}

/// <summary>Where the choices of the keys are kept: a text for each name.</summary>
internal interface IKeyStore
{
    bool TryGet(string name, out string value);

    void Set(string name, string value);

    void Remove(string name);
}

/// <summary>The choices kept in the player's own data (<c>modData</c>, so each save has its own).</summary>
internal sealed class ModDataKeyStore : IKeyStore
{
    private readonly Farmer player;

    public ModDataKeyStore(Farmer player)
    {
        this.player = player;
    }

    public bool TryGet(string name, out string value)
    {
        if (this.player.modData.TryGetValue(name, out string? text) && text is not null)
        {
            value = text;
            return true;
        }

        value = string.Empty;
        return false;
    }

    public void Set(string name, string value) => this.player.modData[name] = value;

    public void Remove(string name) => this.player.modData.Remove(name);
}

/// <summary>The choices kept in memory (for the checks which run without the game).</summary>
internal sealed class MemoryKeyStore : IKeyStore
{
    public Dictionary<string, string> Values { get; } = new();

    public bool TryGet(string name, out string value) => this.Values.TryGetValue(name, out value!);

    public void Set(string name, string value) => this.Values[name] = value;

    public void Remove(string name) => this.Values.Remove(name);
}

/// <summary>
/// The keys and the gamepad buttons of the four actions. By default they follow the options of the game (and X, A, Y and B on a gamepad); the player can
/// choose others, and only what was changed is kept in the save. Giving an action a key or a button which another action has makes the two swap. The keys
/// are read into arrays when this is made and when a choice changes, so reading them while playing makes nothing new.
/// </summary>
internal sealed class KeyBindings
{
    private const string Prefix = "br93.JunimoNonogram/keys/";
    private static readonly string[] Names = { "contains", "not-contains", "finish", "leave" };
    private static readonly Buttons[] DefaultPads = { Buttons.X, Buttons.A, Buttons.Y, Buttons.B };

    // the gamepad buttons which can be given to an action (the directions are for moving, and Start is the menu of the game)
    private static readonly Buttons[] AllowedPads =
    {
        Buttons.A, Buttons.B, Buttons.X, Buttons.Y, Buttons.LeftShoulder, Buttons.RightShoulder, Buttons.LeftTrigger, Buttons.RightTrigger,
        Buttons.LeftStick, Buttons.RightStick, Buttons.Back
    };

    private readonly IKeyStore store;
    private readonly Keys[][] defaultKeys;
    private readonly Keys[] reservedKeys;
    private readonly Keys[][] keys = new Keys[Names.Length][];
    private readonly Buttons[] pads = new Buttons[Names.Length];

    /// <param name="store">Where the choices are kept.</param>
    /// <param name="defaultKeys">The keys of each action when nothing was chosen (at least one each).</param>
    /// <param name="reservedKeys">The keys which can't be given to an action: the ones which move the cursor.</param>
    public KeyBindings(IKeyStore store, Keys[][] defaultKeys, Keys[] reservedKeys)
    {
        this.store = store;
        this.defaultKeys = defaultKeys;
        this.reservedKeys = reservedKeys;
        this.Load();
    }

    public static int ActionCount => Names.Length;

    /// <summary>The keys and buttons of the player, with the options of the game as the starting point.</summary>
    public static KeyBindings ForPlayer(Farmer player)
    {
        Options options = Game1.options;
        var defaults = new[]
        {
            OrElse(KeysOf(options.useToolButton), Keys.C),
            OrElse(KeysOf(options.actionButton), Keys.X),
            new[] { Keys.Enter },
            OrElse(Without(KeysOf(options.menuButton), Keys.Escape), Keys.E)
        };

        var reserved = new List<Keys>();
        reserved.AddRange(KeysOf(options.moveUpButton, Keys.Up));
        reserved.AddRange(KeysOf(options.moveDownButton, Keys.Down));
        reserved.AddRange(KeysOf(options.moveLeftButton, Keys.Left));
        reserved.AddRange(KeysOf(options.moveRightButton, Keys.Right));
        return new KeyBindings(new ModDataKeyStore(player), defaults, reserved.ToArray());
    }

    /// <summary>The keys the game has for a button, plus some fixed ones.</summary>
    public static Keys[] KeysOf(InputButton[] button, params Keys[] extra)
    {
        var found = new List<Keys>(extra);
        foreach (Keys key in Enum.GetValues(typeof(Keys)))
        {
            if (key != Keys.None && !found.Contains(key) && Game1.options.doesInputListContain(button, key))
                found.Add(key);
        }

        return found.ToArray();
    }

    private static Keys[] Without(Keys[] list, Keys removed)
    {
        var kept = new List<Keys>(list.Length);
        foreach (Keys key in list)
        {
            if (key != removed)
                kept.Add(key);
        }

        return kept.ToArray();
    }

    private static Keys[] OrElse(Keys[] list, Keys fallback) => list.Length > 0 ? list : new[] { fallback };

    /// <summary>The keys of an action (the first one is the one shown and the one which swaps).</summary>
    public Keys[] KeysFor(KeyAction action) => this.keys[(int)action];

    public Buttons PadFor(KeyAction action) => this.pads[(int)action];

    /// <summary>False for a key which can't be given to an action: Esc (it always leaves) and the keys which move the cursor.</summary>
    public bool IsKeyAllowed(Keys key) => key != Keys.None && key != Keys.Escape && Array.IndexOf(this.reservedKeys, key) < 0;

    public static bool IsPadAllowed(Buttons button) => Array.IndexOf(AllowedPads, button) >= 0;

    /// <summary>Gives an action a key. If another action had it, that one gets the key this one had, and it is returned.</summary>
    public KeyAction? AssignKey(KeyAction action, Keys key)
    {
        int index = (int)action;
        Keys had = this.keys[index][0];
        int other = -1;
        for (int i = 0; i < this.keys.Length; i++)
        {
            if (i != index && Array.IndexOf(this.keys[i], key) >= 0)
            {
                other = i;
                break;
            }
        }

        if (other >= 0)
            this.SetKey(other, had);

        this.SetKey(index, key);
        return other >= 0 ? (KeyAction)other : null;
    }

    /// <summary>Gives an action a gamepad button. If another action had it, that one gets the button this one had, and it is returned.</summary>
    public KeyAction? AssignPad(KeyAction action, Buttons button)
    {
        int index = (int)action;
        Buttons had = this.pads[index];
        int other = -1;
        for (int i = 0; i < this.pads.Length; i++)
        {
            if (i != index && this.pads[i] == button)
            {
                other = i;
                break;
            }
        }

        if (other >= 0)
            this.SetPad(other, had);

        this.SetPad(index, button);
        return other >= 0 ? (KeyAction)other : null;
    }

    /// <summary>Forgets every choice: the actions go back to the keys of the game.</summary>
    public void Reset()
    {
        for (int i = 0; i < Names.Length; i++)
        {
            this.store.Remove(Prefix + Names[i] + "/key");
            this.store.Remove(Prefix + Names[i] + "/pad");
        }

        this.Load();
    }

    /// <summary>The name of a gamepad button, as short as it can be.</summary>
    public static string PadName(Buttons button)
    {
        return button switch
        {
            Buttons.LeftShoulder => "LB",
            Buttons.RightShoulder => "RB",
            Buttons.LeftTrigger => "LT",
            Buttons.RightTrigger => "RT",
            Buttons.LeftStick => "LS",
            Buttons.RightStick => "RS",
            _ => button.ToString()
        };
    }

    private void Load()
    {
        for (int i = 0; i < Names.Length; i++)
        {
            this.keys[i] = this.store.TryGet(Prefix + Names[i] + "/key", out string keyText) && Enum.TryParse(keyText, out Keys key) && this.IsKeyAllowed(key)
                ? new[] { key }
                : this.defaultKeys[i];
            this.pads[i] = this.store.TryGet(Prefix + Names[i] + "/pad", out string padText) && Enum.TryParse(padText, out Buttons pad) && IsPadAllowed(pad)
                ? pad
                : DefaultPads[i];
        }
    }

    private void SetKey(int index, Keys key)
    {
        this.keys[index] = new[] { key };
        this.store.Set(Prefix + Names[index] + "/key", key.ToString());
    }

    private void SetPad(int index, Buttons button)
    {
        this.pads[index] = button;
        this.store.Set(Prefix + Names[index] + "/pad", button.ToString());
    }
}
