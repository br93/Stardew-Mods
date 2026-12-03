using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace MoonlitConfections;

/// <summary>The mod entry point.</summary>
internal sealed class ModEntry : Mod
{
    /// <summary>The asset name of the ghost's letter stationery, used by letters as [letterbg &lt;name&gt; 0].</summary>
    private string LetterBackgroundAsset = null!;

    /// <summary>The mail ID of the ghost's invitation letter.</summary>
    private string InvitationLetterId = null!;

    public override void Entry(IModHelper helper)
    {
        string modId = this.ModManifest.UniqueID;
        this.LetterBackgroundAsset = $"Mods/{modId}/LetterBackground";
        this.InvitationLetterId = $"{modId}_Invitation";

        helper.Events.Content.AssetRequested += this.OnAssetRequested;
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo(this.LetterBackgroundAsset))
        {
            e.LoadFromModFile<Texture2D>("assets/letter-bg.png", AssetLoadPriority.Medium);
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/mail"))
        {
            e.Edit(asset =>
            {
                // format: <letter text>[#]<letter title>, where ^ is a line break and @ is the player name
                string text = this.Helper.Translation.Get("mail.invitation.text");
                string title = this.Helper.Translation.Get("mail.invitation.title");
                asset.AsDictionary<string, string>().Data[this.InvitationLetterId] =
                    $"[letterbg {this.LetterBackgroundAsset} 0][textcolor white]{text}[#]{title}";
            });
        }
    }
}
