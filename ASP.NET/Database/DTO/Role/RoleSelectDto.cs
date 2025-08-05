using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.DTO.Role
{
    public class RoleSelectDto
    {
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string Id { get; set; }

        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public string Name { get; set; }

        [DataMember(Name = "c")]
        [JsonProperty("c")]
        public string Description { get; set; }
    }
}
