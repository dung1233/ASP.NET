using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.DTO.Admin
{
    public class AdminLoginRequestDto
    {
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string Username { get; set; }

        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public string Password { get; set; }
    }
}
