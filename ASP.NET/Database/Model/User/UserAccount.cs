using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.Model.User
{
    public class UserAccount
    {
        [BsonId]
        [BsonElement("_id")]
        [DataMember(Name = "_id")]
        [JsonProperty("_id")]
        public ObjectId Id { get; set; }                // UserId, MongoDB tự sinh

        [BsonElement("a")]
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string UserName { get; set; }

        [BsonElement("b")]
        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public string PasswordHash { get; set; }

        [BsonElement("c")]
        [DataMember(Name = "c")]
        [JsonProperty("c")]
        public string Email { get; set; }

        [BsonElement("d")]
        [DataMember(Name = "d")]
        [JsonProperty("d")]
        public string FullName { get; set; }

        [BsonElement("e")]
        [DataMember(Name = "e")]
        [JsonProperty("e")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("f")]
        [DataMember(Name = "f")]
        [JsonProperty("f")]
        public string RoleId { get; set; }              // Tham chiếu tới Role
    }

}
