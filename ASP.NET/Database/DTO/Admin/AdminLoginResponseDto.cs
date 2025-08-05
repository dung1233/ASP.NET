using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace ASP.NET.Database.DTO.Admin
{
    public class AdminLoginResponseDto
    {
        [DataMember(Name = "a")]
        [JsonProperty("a")]
        public string Username { get; set; }

        [DataMember(Name = "b")]
        [JsonProperty("b")]
        public string RoleId { get; set; }

        [DataMember(Name = "c")]
        [JsonProperty("c")]
        public string Token { get; set; }

        //[DataMember(Name = "d")]
        //[JsonProperty("d")]
        //public DateTime ExpiresAt { get; set; }

        //[DataMember(Name = "e")]
        //[JsonProperty("e")]
        //public string UserId { get; set; }
    }
}
