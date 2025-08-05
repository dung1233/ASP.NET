using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.Model.Admin
{
    public class AdminAccount
    {
        [BsonId]
        [BsonElement("_id")]
        [DataMember(Name = "_id")]
        [JsonProperty("_id")]
        public ObjectId Id { get; set; }

        [BsonElement("a")]
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string Username { get; set; }

        [BsonElement("b")]
        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public string PasswordHash { get; set; }

        [BsonElement("c")]
        [DataMember(Name = "c")]
        [JsonProperty("c")]
        public string RoleId { get; set; }
    }
}
