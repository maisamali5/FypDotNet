using System;
using System.IO;
using System.Drawing; // requires System.Drawing.Common
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace FypDotNet.Services
{
    public interface IEmbeddingService
    {
        float[] GenerateEmbedding(string base64Image);
    }
    public class EmbeddingService : IEmbeddingService
    {
        private readonly InferenceSession _session;

        public EmbeddingService()
        {
            // Load your ONNX model
            var modelPath = Path.Combine(Directory.GetCurrentDirectory(), "Models", "faceNet.onnx");
            _session = new InferenceSession(modelPath);
        }

        public float[] GenerateEmbedding(string base64Image)
        {
            // Decode base64 → Image
            byte[] imgBytes = Convert.FromBase64String(base64Image);
            using var ms = new MemoryStream(imgBytes);
            using var img = Image.FromStream(ms);

            // Resize to 160x160 (as required by your ONNX model)
            using var resized = new Bitmap(img, new Size(160, 160));

            // Create tensor in NHWC format [1, 160, 160, 3]
            var inputTensor = new DenseTensor<float>(new[] { 1, 160, 160, 3 });

            for (int y = 0; y < 160; y++)
            {
                for (int x = 0; x < 160; x++)
                {
                    var pixel = resized.GetPixel(x, y);

                    // normalize pixel values to [0,1]
                    inputTensor[0, y, x, 0] = pixel.R / 255f;
                    inputTensor[0, y, x, 1] = pixel.G / 255f;
                    inputTensor[0, y, x, 2] = pixel.B / 255f;
                }
            }

            // Auto-detect input/output names from model
            string inputName = _session.InputMetadata.Keys.First();
            string outputName = _session.OutputMetadata.Keys.First();

            var inputs = new List<NamedOnnxValue>
    {
        NamedOnnxValue.CreateFromTensor(inputName, inputTensor)
    };

            using var results = _session.Run(inputs);

            // Get embeddings (vector output)
            var output = results.First(r => r.Name == outputName)
                                   .AsEnumerable<float>()
                                   .ToArray();
            return output; // model embedding (e.g., d128 or d512 vector)
        }
    }

    }
