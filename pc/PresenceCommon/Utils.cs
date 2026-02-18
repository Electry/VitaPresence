using DiscordRPC;
using DiscordRPC.Helper;
using PresenceCommon.Types;

namespace PresenceCommon
{
    public static class Utils
    {
        public static string GetLargeImageURL(string contentId) { 
            string region = "US";
            string lang = "en";

            // ASIA
            if (contentId.StartsWith("H")) { region = "SG"; }
            // EUROPE
            else if (contentId.StartsWith("E")) { region = "GB"; }
            // JAPAN
            else if (contentId.StartsWith("J")) { region = "JP"; lang = "ja"; }

            string url = $"https://store.playstation.com/store/api/chihiro/00_09_000/container/{region}/{lang}/19/{contentId}/1534563384000/image";

            return url;
        }

        public static RichPresence CreateDiscordPresence(Title title, Timestamps time, string state = "")
        {
            RichPresence presence = new RichPresence()
            {
                State = state
            };

            Assets assets = new Assets {};

            if (title.Index == 0)
            {
                assets.LargeImageText = "LiveArea";
                //assets.LargeImageKey = $"0{0x0100000000001000:x}";
                presence.Details = "In the LiveArea";
            }
            else
            {
                assets.LargeImageText = title.TitleName;
                //assets.LargeImageKey = $"0{title.TitleID:x}";
                if (!string.IsNullOrEmpty(title.ContentID)) { assets.LargeImageKey = GetLargeImageURL(title.ContentID); }
                presence.Details = $"{title.TitleName}";
            }
            presence.Assets = assets;
            presence.Timestamps = time;

            return presence;
        }
    }
}
