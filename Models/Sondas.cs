using System.Text.Json.Serialization;

namespace LumaSync.Models
{

    class SondasResponse
    {
        public string code { get; set; }
        public string message { get; set; }
        [JsonPropertyName("probes")]
        public Sonda[] sondas { get; set; }
    }
    public class Sonda
    {
        public string id { get; set; }
        public string name { get; set; }
        public string encoding { get; set; }
    }
}