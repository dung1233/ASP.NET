using ASP.NET.Database.DTO.Permission;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.DTO.Role
{
    public class RoleDetailDto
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

        [DataMember(Name = "d")]
        [JsonProperty("d")]
        public List<PermissionDetailDto> Permissions { get; set; }

        [DataMember(Name = "e")]
        [JsonProperty("e")]
        public bool IsActive { get; set; }

        [DataMember(Name = "f")]
        [JsonProperty("f")]
        public DateTime CreatedAt { get; set; }
    }
}
