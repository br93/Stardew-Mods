using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Input;
using StardewValley;

namespace MoonlitConfections;

/// <summary>The keys and pad buttons of the lanes of the minigame. By default each lane uses what the game has set (A is the action button, X the use tool button, B cancel and Y the menu). The player can choose others, and the choices are kept in the save.</summary>
public class LaneBindings
{
    private readonly string Prefix;

    /// <param name="modId">The unique ID of the mod, which starts the keys of the save.</param>
    public LaneBindings(string modId)
    {
        this.Prefix = $"{modId}/Bind/";
    }

    private string KeyOf(string lane) => $"{this.Prefix}{lane}/Key";

    private string PadKeyOf(string lane) => $"{this.Prefix}{lane}/Pad";

    /// <summary>The keys the game has set for cancel and back. If the options don't have them, it is Escape.</summary>
    public static InputButton[] CancelButtons()
    {
        var field = typeof(Options).GetField("cancelButton");
        return field?.GetValue(Game1.options) as InputButton[] ?? new[] { new InputButton(Keys.Escape) };
    }

    /// <summary>The keyboard and mouse inputs of a lane as the game has them set.</summary>
    private static IEnumerable<string> DefaultTokens(string lane)
    {
        InputButton[] buttons = lane == "A" ? Game1.options.actionButton : lane == "X" ? Game1.options.useToolButton : lane == "B" ? CancelButtons() : Game1.options.menuButton;
        return buttons.Select(button => button.mouseLeft ? "MouseLeft" : button.mouseRight ? "MouseRight" : button.key.ToString());
    }

    /// <summary>The keyboard and mouse inputs of a lane, such as Q, MouseLeft or MouseRight.</summary>
    public IReadOnlyList<string> Tokens(string lane)
    {
        return Game1.player.modData.TryGetValue(this.KeyOf(lane), out string? value) && value.Length > 0
            ? new[] { value }
            : DefaultTokens(lane).ToArray();
    }

    /// <summary>The pad button of a lane.</summary>
    public Buttons Pad(string lane)
    {
        if (Game1.player.modData.TryGetValue(this.PadKeyOf(lane), out string? value) && Enum.TryParse(value, out Buttons pad))
            return pad;

        return lane switch { "A" => Buttons.A, "X" => Buttons.X, "B" => Buttons.B, _ => Buttons.Y };
    }

    public bool MatchesKey(string lane, Keys key) => this.Tokens(lane).Contains(key.ToString());

    public bool MatchesMouse(string lane, bool left) => this.Tokens(lane).Contains(left ? "MouseLeft" : "MouseRight");

    /// <summary>The keys and mouse buttons of a lane, to show on the screen.</summary>
    public string DescribeKeys(string lane) => string.Join(" / ", this.Tokens(lane).Select(DescribeToken));

    /// <summary>The pad button of a lane, to show on the screen.</summary>
    public string DescribePad(string lane) => PadName(this.Pad(lane));

    private static string DescribeToken(string token) => token == "MouseLeft" ? "Left click" : token == "MouseRight" ? "Right click" : token;

    /// <summary>The pad button of a lane, as short as it can be, to write on the note.</summary>
    public string Symbol(string lane)
    {
        Buttons button = this.Pad(lane);
        return button switch
        {
            Buttons.DPadUp => "Up",
            Buttons.DPadDown => "Down",
            Buttons.DPadLeft => "Left",
            Buttons.DPadRight => "Right",
            Buttons.LeftThumbstickUp => "LS Up",
            Buttons.LeftThumbstickDown => "LS Dn",
            Buttons.LeftThumbstickLeft => "LS Lf",
            Buttons.LeftThumbstickRight => "LS Rt",
            Buttons.RightThumbstickUp => "RS Up",
            Buttons.RightThumbstickDown => "RS Dn",
            Buttons.RightThumbstickLeft => "RS Lf",
            Buttons.RightThumbstickRight => "RS Rt",
            _ => PadName(button)
        };
    }

    /// <summary>A short name for a pad button.</summary>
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
            Buttons.DPadUp => "D-pad Up",
            Buttons.DPadDown => "D-pad Down",
            Buttons.DPadLeft => "D-pad Left",
            Buttons.DPadRight => "D-pad Right",
            _ => button.ToString()
        };
    }

    /// <summary>Give a lane a key or mouse button. If another lane has it, the two swap.</summary>
    /// <param name="lane">The lane to change.</param>
    /// <param name="token">The key (such as Q) or MouseLeft or MouseRight.</param>
    /// <param name="lanes">The lanes of the song.</param>
    /// <returns>The lane which swapped with it, or null.</returns>
    public string? AssignKey(string lane, string token, IEnumerable<string> lanes)
    {
        string had = this.Tokens(lane).First();
        string? other = lanes.FirstOrDefault(candidate => candidate != lane && this.Tokens(candidate).Contains(token));
        if (other != null)
            Game1.player.modData[this.KeyOf(other)] = had;
        Game1.player.modData[this.KeyOf(lane)] = token;
        return other;
    }

    /// <summary>Give a lane a pad button. If another lane has it, the two swap.</summary>
    /// <returns>The lane which swapped with it, or null.</returns>
    public string? AssignPad(string lane, Buttons button, IEnumerable<string> lanes)
    {
        Buttons had = this.Pad(lane);
        string? other = lanes.FirstOrDefault(candidate => candidate != lane && this.Pad(candidate) == button);
        if (other != null)
            Game1.player.modData[this.PadKeyOf(other)] = had.ToString();
        Game1.player.modData[this.PadKeyOf(lane)] = button.ToString();
        return other;
    }

    /// <summary>Forget every choice, so the lanes go back to what the game has set.</summary>
    public void Reset()
    {
        foreach (string key in Game1.player.modData.Keys.Where(key => key.StartsWith(this.Prefix)).ToList())
            Game1.player.modData.Remove(key);
    }
}
