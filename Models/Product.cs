using Newtonsoft.Json;

namespace MVCandModernAPI.Models
{
    public class Product
    {
        [JsonProperty("id")]
        public int id { get; set; }

        [JsonProperty("name")]
        public string name { get; set; }

        [JsonProperty("price")]
        public float price { get; set; }

        [JsonProperty("qty")]
        public int qty { get; set; }
    }
}
