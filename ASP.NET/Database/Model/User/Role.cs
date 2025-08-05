using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.Model.User
{
    public class Role
    {
        [BsonId]
        [BsonElement("_id")]
        [DataMember(Name = "_id")]
        [JsonProperty("_id")]
        public ObjectId Id { get; set; }

        [BsonElement("a")]
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string Name { get; set; } // Tên role (Nhân viên, Admin...)

        [BsonElement("b")]
        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public List<string> Permissions { get; set; } // Danh sách mã quyền

        [BsonElement("c")]
        [DataMember(Name = "c")]
        [JsonProperty("c")]
        public string Description { get; set; } // Mô tả role

        [BsonElement("d")]
        [DataMember(Name = "d")]
        [JsonProperty("d")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("e")]
        [DataMember(Name = "e")]
        [JsonProperty("e")]
        public bool IsActive { get; set; } = true;    // Danh sách quyền
    }

}
