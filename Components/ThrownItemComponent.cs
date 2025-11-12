using CallAirDrop.Models;
using Rocket.Unturned.Chat;
using Rocket.Unturned.Player;
using SDG.Unturned;
using UnityEngine;

namespace CallAirDrop.Components
{
    public class ThrownItemComponent : MonoBehaviour
    {
        private CallAirDropPlugin pluginInstance => CallAirDropPlugin.Instance;
        public CallAirDropItem CallAirDropItem { get; internal set; }
        public UnturnedPlayer Player { get; internal set; }
        public ushort ItemId { get; internal set; }

        private Vector3 lastPosition = Vector3.zero;
        private float checkInterval = 0.5f;
        private float timeSinceLastMove = 0f;
        private float stationaryTimeRequired = 2f; // Item harus diam selama 2 detik

        void Start()
        {
            InvokeRepeating(nameof(CheckPosition), checkInterval, checkInterval);
        }

        void CheckPosition()
        {
            Vector3 currentPosition = transform.position;

            // Cek jika item sudah tidak bergerak
            if (Vector3.Distance(currentPosition, lastPosition) < 0.1f)
            {
                timeSinceLastMove += checkInterval;

                // Jika item sudah diam cukup lama, panggil airdrop
                if (timeSinceLastMove >= stationaryTimeRequired)
                {
                    CancelInvoke(nameof(CheckPosition));
                    CallAirdrop();
                    Destroy(gameObject);
                }
            }
            else
            {
                // Item masih bergerak, reset timer
                timeSinceLastMove = 0f;
                lastPosition = currentPosition;
            }
        }

        void OnDestroy()
        {
            CancelInvoke(nameof(CheckPosition));
        }

        private void CallAirdrop()
        {
            if (pluginInstance == null || CallAirDropItem == null || Player == null)
            {
                return;
            }

            Vector3 position = transform.position;
            ushort airdropId = CallAirDropItem.AirdropId;
            float speed = CallAirDropItem.AirdropSpeed > 0 
                ? CallAirDropItem.AirdropSpeed 
                : (pluginInstance.Configuration.Instance?.DefaultAirdropSpeed ?? 128f);

            // Panggil airdrop menggunakan LevelManager
            LevelManager.airdrop(position, airdropId, speed);

            // Kirim broadcast jika diaktifkan
            var config = pluginInstance.Configuration.Instance;
            if (config != null && config.BroadcastEnabled)
            {
                string message = config.BroadcastMessage
                    .Replace("{player}", Player.DisplayName)
                    .Replace("{item}", CallAirDropItem.ItemName ?? ItemId.ToString())
                    .Replace("[[", "<")
                    .Replace("]]", ">");

                UnityEngine.Color color = UnturnedChat.GetColorFromName(
                    config.MessageColor ?? "yellow", 
                    UnityEngine.Color.yellow);

                string iconUrl = string.IsNullOrEmpty(config.BroadcastIconUrl)
                    ? null
                    : config.BroadcastIconUrl;

                ChatManager.serverSendMessage(
                    message, 
                    color, 
                    null, 
                    null, 
                    EChatMode.SAY, 
                    iconUrl, 
                    true);
            }

            pluginInstance.LogInfo($"{Player.DisplayName} memanggil airdrop ID {airdropId} di posisi {position} menggunakan item {ItemId}");
        }
    }
}

