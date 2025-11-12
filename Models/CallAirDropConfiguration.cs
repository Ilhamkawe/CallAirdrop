using System.Collections.Generic;
using System.Xml.Serialization;

namespace CallAirDrop.Models
{
    public class CallAirDropConfiguration
    {
        [XmlArrayItem("Item")]
        public List<CallAirDropItem> Items { get; set; } = new List<CallAirDropItem>();

        [XmlAttribute]
        public float DefaultAirdropSpeed { get; set; } = 128f;

        [XmlAttribute]
        public string MessageColor { get; set; } = "yellow";

        [XmlAttribute]
        public bool BroadcastEnabled { get; set; } = true;

        [XmlAttribute]
        public string BroadcastMessage { get; set; } = "[[b]]{player}[[/b]] memanggil airdrop dengan {item}!";

        [XmlAttribute]
        public string BroadcastIconUrl { get; set; } = "";

        public CallAirDropItem GetItemById(ushort itemId)
        {
            return Items?.Find(x => x.ItemId == itemId && x.Enabled);
        }
    }
}

