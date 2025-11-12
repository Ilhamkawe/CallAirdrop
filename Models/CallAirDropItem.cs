using System.Xml.Serialization;

namespace CallAirDrop.Models
{
    public class CallAirDropItem
    {
        [XmlAttribute]
        public ushort ItemId { get; set; }

        [XmlAttribute]
        public string ItemName { get; set; }

        [XmlAttribute]
        public ushort AirdropId { get; set; }

        [XmlAttribute]
        public float AirdropSpeed { get; set; }

        [XmlAttribute]
        public bool Enabled { get; set; } = true;

        public bool ShouldSerializeItemName() => !string.IsNullOrEmpty(ItemName);
        public bool ShouldSerializeAirdropSpeed() => AirdropSpeed > 0;
    }
}

