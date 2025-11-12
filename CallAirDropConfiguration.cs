using CallAirDrop.Models;
using Rocket.API;

namespace CallAirDrop
{
    public class CallAirDropConfiguration : IRocketPluginConfiguration
    {
        public Models.CallAirDropConfiguration Instance { get; set; } = new Models.CallAirDropConfiguration();

        public void LoadDefaults()
        {
            Instance = new Models.CallAirDropConfiguration
            {
                Items = new System.Collections.Generic.List<CallAirDropItem>(),
                DefaultAirdropSpeed = 128f,
                MessageColor = "yellow",
                BroadcastEnabled = true,
                BroadcastMessage = "[[b]]{player}[[/b]] memanggil airdrop dengan {item}!",
                BroadcastIconUrl = ""
            };
        }
    }
}

