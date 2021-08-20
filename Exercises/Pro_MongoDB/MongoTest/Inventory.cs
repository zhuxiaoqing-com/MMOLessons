using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
namespace App
{
    public class Inventory : Entity
    {
        public string status { get; set; }
        public string item { get; set; }

        public int qty { get; set; }

        [BsonElement("size")]
		[BsonIgnoreIfNull]
        public Size size { get; set; }

    }

    public class Size{
        [BsonElement("h")]
        public double height { get; set; }

        [BsonElement("w")]
        public double width { get; set; }

        public string uom { get; set; }
    }
}