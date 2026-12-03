using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace MoonlitConfections;

/// <summary>The mod entry point.</summary>
internal sealed class ModEntry : Mod
{
    /// <summary>The asset name of the ghost's letter stationery, used by letters as [letterbg &lt;name&gt; 0].</summary>
    private string LetterBackgroundAsset = null!;

    public override void Entry(IModHelper helper)
    {
        this.LetterBackgroundAsset = $"Mods/{this.ModManifest.UniqueID}/LetterBackground";
        helper.Events.Content.AssetRequested += this.OnAssetRequested;
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo(this.LetterBackgroundAsset))
            e.LoadFromModFile<Texture2D>("assets/letter-bg.png", AssetLoadPriority.Medium);
    }
}
