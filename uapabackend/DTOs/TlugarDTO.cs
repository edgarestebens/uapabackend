using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace uapabackend.DTOs
{
    public class TlugarDTO
    {
        [JsonPropertyName("Codigo")]
        public required string LUGA_CODIGO { get; set; }
        [JsonPropertyName("Descripcion")]
        public string? LUGA_DESCRIPCION { get; set; }

    }
}
