using Newtonsoft.Json;

namespace GuitarStore.Repository.Models
{
    public record GuitarDTO
    {
        /// <summary>
        /// Id of the guitar
        /// </summary>
        [JsonProperty("id")]
        public Guid Id { get; init; }

        /// <summary>
        /// Make of the guitar
        /// </summary>
        [JsonProperty("make")]
        public string Make { get; init; } = string.Empty;

        /// <summary>
        /// Model of the guitar
        /// </summary>
        [JsonProperty("model")]
        public string Model { get; init; } = string.Empty;

        /// <summary>
        /// Number of frets of the guitar
        /// </summary>
        [JsonProperty("numberOfFrets")]
        public int NumberOfFrets { get; init; }

        /// <summary>
        /// String gauge of the guitar
        /// </summary>
        [JsonProperty("stringGauge")]
        public string StringGauge { get; init; } = string.Empty;

        /// <summary>
        /// Pice of the guitar
        /// </summary>
        [JsonProperty("price")]
        public double Price { get; init; }
    }
}
