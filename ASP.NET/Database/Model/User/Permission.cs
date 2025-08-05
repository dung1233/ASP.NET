using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.Model.User
{
    public class Permission
    {
        [BsonId]
        [BsonElement("_id")]
        [DataMember(Name = "_id")]
        [JsonProperty("_id")]
        public ObjectId Id { get; set; }

        [BsonElement("a")]
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string Code { get; set; } // Mã quyền: "VIEW_CUSTOMER", "CREATE_ORDER"...

        [BsonElement("b")]
        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public string Name { get; set; } // Tên quyền hiển thị

        [BsonElement("c")]
        [DataMember(Name = "c")]
        [JsonProperty("c")]
        public string Description { get; set; } // Mô tả quyền

        [BsonElement("d")]
        [DataMember(Name = "d")]
        [JsonProperty("d")]
        public string Module { get; set; } // Module: "Customer", "Order", "Report"...

        [BsonElement("e")]
        [DataMember(Name = "e")]
        [JsonProperty("e")]
        public DateTime CreatedAt { get; set; }
    }
}
