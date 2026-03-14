using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.Drawing;

namespace DACS.Helpers
{
    public class LicensePlateDetector
    {
        private readonly InferenceSession _session;
        private readonly int _inputWidth = 640;
        private readonly int _inputHeight = 640;
        private readonly float _confThreshold = 0.4f;

        public LicensePlateDetector(string modelPath)
        {
            _session = new InferenceSession(modelPath);
        }

        public Rect? DetectPlate(Bitmap bitmap)
        {
            var srcMat = BitmapConverter.ToMat(bitmap);
            var resized = srcMat.Resize(new OpenCvSharp.Size(_inputWidth, _inputHeight));
            var inputTensor = new DenseTensor<float>(new[] { 1, 3, _inputHeight, _inputWidth });

            for (int y = 0; y < _inputHeight; y++)
            {
                for (int x = 0; x < _inputWidth; x++)
                {
                    var pixel = resized.At<Vec3b>(y, x);
                    inputTensor[0, 0, y, x] = pixel[2] / 255.0f;
                    inputTensor[0, 1, y, x] = pixel[1] / 255.0f;
                    inputTensor[0, 2, y, x] = pixel[0] / 255.0f;
                }
            }

            var inputs = new List<NamedOnnxValue>
            {
                NamedOnnxValue.CreateFromTensor("images", inputTensor)
            };

            using var results = _session.Run(inputs);
            var output = results.First().AsEnumerable<float>().ToArray();

            float bestConf = 0;
            Rect? bestBox = null;
            for (int i = 0; i < output.Length; i += 6)
            {
                float conf = output[i + 4];
                if (conf > _confThreshold)
                {
                    float x = output[i];
                    float y = output[i + 1];
                    float w = output[i + 2];
                    float h = output[i + 3];

                    int left = (int)((x - w / 2) / _inputWidth * bitmap.Width);
                    int top = (int)((y - h / 2) / _inputHeight * bitmap.Height);
                    int width = (int)(w / _inputWidth * bitmap.Width);
                    int height = (int)(h / _inputHeight * bitmap.Height);

                    if (conf > bestConf)
                    {
                        bestConf = conf;
                        bestBox = new Rect(left, top, width, height);
                    }
                }
            }

            return bestBox;
        }
    }
}
