using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.DTO.Role
{
    public class CreateRoleDto
    {
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string Name { get; set; }

        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public List<string> Permissions { get; set; } // Danh sách permission codes

        [DataMember(Name = "c")]
        [JsonProperty("c")]
        public string Description { get; set; }
    }
}
