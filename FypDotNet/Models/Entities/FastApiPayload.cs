using System.Text.Json.Serialization;

namespace FypDotNet.Models.Entities
{
    public class FastApiPayload
    {
        public class DetectionDto
        {
            [JsonPropertyName("type")]
            public string Type { get; set; }

            [JsonPropertyName("class")]
            public string Class { get; set; }

            [JsonPropertyName("confidence")]
            public double Confidence { get; set; }

            [JsonPropertyName("bbox")]
            public List<int>? Bbox { get; set; }  // only for products

            [JsonPropertyName("faceImg")]
            public string? FaceImg { get; set; }  // only for faces
        }

        public class FastApiPayloadDto
        {
            [JsonPropertyName("camera_id")]
            public string CameraId { get; set; }

            [JsonPropertyName("timestamp")]
            public string Timestamp { get; set; }

            [JsonPropertyName("detections")]
            public List<DetectionDto> Detections { get; set; }
        }
    }
}
