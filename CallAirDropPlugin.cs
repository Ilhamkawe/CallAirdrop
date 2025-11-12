using CallAirDrop.Components;
using CallAirDrop.Models;
using Rocket.API;
using Rocket.API.Collections;
using Rocket.Core;
using Rocket.Core.Plugins;
using Rocket.Unturned.Player;
using SDG.Unturned;
using System;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;
using Logger = Rocket.Core.Logging.Logger;

namespace CallAirDrop
{
    public class CallAirDropPlugin : RocketPlugin<CallAirDropConfiguration>
    {
        public static CallAirDropPlugin Instance { get; private set; }

        protected override void Load()
        {
            Instance = this;

            // Load konfigurasi custom items
            LoadCustomItems();

            // Subscribe ke event ketika item dilempar
            UseableThrowable.onThrowableSpawned += OnThrowableSpawned;

            Logger.Log($"{Name} {Assembly.GetName().Version.ToString(3)} telah dimuat!", ConsoleColor.Yellow);
            Logger.Log($"Terdapat {Configuration.Instance?.Items?.Count ?? 0} item yang dikonfigurasi untuk memanggil airdrop.");
        }

        protected override void Unload()
        {
            UseableThrowable.onThrowableSpawned -= OnThrowableSpawned;
            Instance = null;

            Logger.Log($"{Name} telah di-unload!", ConsoleColor.Yellow);
        }

        public override TranslationList DefaultTranslations => new()
        {
            { "ItemNotFound", "Item dengan ID {0} tidak ditemukan dalam konfigurasi." },
            { "ItemDisabled", "Item dengan ID {0} dinonaktifkan." },
            { "AirdropCalled", "Airdrop berhasil dipanggil di posisi Anda!" }
        };

        private void OnThrowableSpawned(UseableThrowable useable, GameObject throwable)
        {
            if (useable?.equippedThrowableAsset == null || throwable == null)
            {
                return;
            }

            ushort itemId = useable.equippedThrowableAsset.id;
            CallAirDropItem configItem = Configuration.Instance?.GetItemById(itemId);

            if (configItem == null)
            {
                return; // Item tidak dikonfigurasi untuk memanggil airdrop
            }

            // Tambahkan component untuk melacak item yang dilempar
            ThrownItemComponent component = throwable.AddComponent<ThrownItemComponent>();
            component.CallAirDropItem = configItem;
            component.Player = UnturnedPlayer.FromPlayer(useable.player);
            component.ItemId = itemId;

            LogDebug($"Item {itemId} ({configItem.ItemName}) dilempar oleh {component.Player.DisplayName}");
        }

        private void LoadCustomItems()
        {
            string configPath = Path.Combine(Directory, "CallAirDropItems.xml");
            
            if (File.Exists(configPath))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(Models.CallAirDropConfiguration));
                    using (StreamReader reader = new StreamReader(configPath))
                    {
                        Models.CallAirDropConfiguration customConfig = (Models.CallAirDropConfiguration)serializer.Deserialize(reader);
                        
                        // Merge dengan konfigurasi default
                        if (customConfig.Items != null && customConfig.Items.Count > 0)
                        {
                            Configuration.Instance.Items = customConfig.Items;
                            Configuration.Instance.DefaultAirdropSpeed = customConfig.DefaultAirdropSpeed;
                            Configuration.Instance.MessageColor = customConfig.MessageColor;
                            Configuration.Instance.BroadcastEnabled = customConfig.BroadcastEnabled;
                            Configuration.Instance.BroadcastMessage = customConfig.BroadcastMessage;
                            Configuration.Instance.BroadcastIconUrl = customConfig.BroadcastIconUrl;
                            
                            Logger.Log($"Memuat {customConfig.Items.Count} item dari CallAirDropItems.xml", ConsoleColor.Green);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError($"Error loading CallAirDropItems.xml: {ex.Message}");
                }
            }
            else
            {
                // Buat file contoh jika belum ada
                CreateExampleConfig(configPath);
            }
        }

        private void CreateExampleConfig(string path)
        {
            try
            {
                Models.CallAirDropConfiguration exampleConfig = new Models.CallAirDropConfiguration
                {
                    Items = new System.Collections.Generic.List<CallAirDropItem>
                    {
                        new CallAirDropItem
                        {
                            ItemId = 263, // Green Smoke (contoh)
                            ItemName = "Green Smoke",
                            AirdropId = 541, // ID airdrop default
                            AirdropSpeed = 128f,
                            Enabled = true
                        }
                    },
                    DefaultAirdropSpeed = 128f,
                    MessageColor = "yellow",
                    BroadcastEnabled = true,
                    BroadcastMessage = "[[b]]{player}[[/b]] memanggil airdrop dengan {item}!",
                    BroadcastIconUrl = ""
                };

                XmlSerializer serializer = new XmlSerializer(typeof(Models.CallAirDropConfiguration));
                using (StreamWriter writer = new StreamWriter(path))
                {
                    serializer.Serialize(writer, exampleConfig);
                }

                Logger.Log($"File contoh CallAirDropItems.xml telah dibuat di {path}", ConsoleColor.Yellow);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error creating example config: {ex.Message}");
            }
        }

        internal void LogDebug(string message)
        {
            Logger.Log($"Debug >> {message}", ConsoleColor.Gray);
        }

        internal void LogInfo(string message)
        {
            Logger.Log($"{message}");
        }
    }
}

