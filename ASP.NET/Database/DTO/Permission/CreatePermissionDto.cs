using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.DTO.Permission
{
    public class CreatePermissionDto
    {
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string Code { get; set; }

        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public string Name { get; set; }

        [DataMember(Name = "c")]
        [JsonProperty("c")]
        public string Description { get; set; }

        [DataMember(Name = "d")]
        [JsonProperty("d")]
        public string Module { get; set; }
    }
}
