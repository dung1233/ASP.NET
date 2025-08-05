using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.DTO.User
{
    public class CreateUserRequestDto
    {
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string UserName { get; set; }

        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public string Password { get; set; }

        [DataMember(Name = "c")]
        [JsonProperty("c")]
        public string Email { get; set; }

        [DataMember(Name = "d")]
        [JsonProperty("d")]
        public string FullName { get; set; }

        [DataMember(Name = "f")]
        [JsonProperty("f")]
        public string RoleId { get; set; }
    }

}
