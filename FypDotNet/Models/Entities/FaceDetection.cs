using Pgvector;

namespace FypDotNet.Models.Entities
{
    public class FaceDetection
    {
        public int Id { get; set; }
        public string CameraId { get; set; }
        public DateTime Timestamp { get; set; }
        public double Confidence { get; set; }

         //store face embedding (d128 vector)
        public Vector Embedding { get; set; }

    }
}
