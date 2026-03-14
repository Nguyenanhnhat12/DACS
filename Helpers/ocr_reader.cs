using System.Drawing;
using Tesseract;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.IO;
using System;

namespace DACS.Helpers
{
    public static class OCRPlateRecognizer
    {
        private static readonly LicensePlateDetector _detector;

        static OCRPlateRecognizer()
        {
            var modelPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "models", "yolov5s-plate.onnx");
            _detector = new LicensePlateDetector(modelPath);
        }

        public static (string plate, string[] characters) RecognizePlate(string imagePath)
        {
            var originalBitmap = new Bitmap(imagePath);

            // Detect biển số bằng YOLOv5
            var plateRect = _detector.DetectPlate(originalBitmap);

            if (plateRect == null)
            {
                return ("", Array.Empty<string>());
            }

            // Crop vùng biển số
            Bitmap plateBitmap = CropBitmap(originalBitmap, plateRect.Value);

            // OCR biển số đã crop
            var ocrResult = "";
            var characters = new List<string>();

            var ocrEngine = new TesseractEngine("./tessdata", "vie+eng", EngineMode.Default);
            using (var pix = ConvertBitmapToPix(plateBitmap))
            {
                using (var page = ocrEngine.Process(pix))
                {
                    ocrResult = page.GetText();
                    characters = ocrResult.ToCharArray().Select(c => c.ToString()).ToList();
                }
            }

            var fixedResult = FixCommonOcrErrors(ocrResult);

            var plate = ExtractValidPlate(fixedResult);
            return (plate, characters.ToArray());
        }

        private static Bitmap CropBitmap(Bitmap bitmap, OpenCvSharp.Rect rect)
        {
            Rectangle netRect = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height);

            // Đảm bảo không bị lỗi crop ngoài biên
            netRect.Intersect(new Rectangle(0, 0, bitmap.Width, bitmap.Height));

            return bitmap.Clone(netRect, bitmap.PixelFormat);
        }

        private static string FixCommonOcrErrors(string text)
        {
            return text
                .Replace("O", "0")
                .Replace("o", "0")
                .Replace("I", "1")
                .Replace("l", "1")
                .Replace("Z", "2")
                .Replace("S", "5")
                .Replace("B", "8");
        }

        private static string ExtractValidPlate(string text)
        {
            var cleanedText = text.Replace(" ", "").Replace("-", "").Replace(".", "").ToUpper();

            var pattern = "\\d{2}[A-Z]{1,2}\\d{4,5}";

            var match = System.Text.RegularExpressions.Regex.Match(cleanedText, pattern);
            if (match.Success)
            {
                return FormatPlate(match.Value);
            }

            var fallbackMatch = System.Text.RegularExpressions.Regex.Match(cleanedText, "[A-Z0-9]{6,}");
            if (fallbackMatch.Success)
            {
                return FormatPlate(fallbackMatch.Value);
            }

            return "";
        }

        private static string FormatPlate(string raw)
        {
            if (raw.Length == 8)
            {
                return $"{raw.Substring(0, 2)}-{raw.Substring(2, 2)} {raw.Substring(4, 3)}.{raw.Substring(7, 1)}";
            }
            if (raw.Length == 9)
            {
                return $"{raw.Substring(0, 2)}-{raw.Substring(2, 2)} {raw.Substring(4, 3)}.{raw.Substring(7, 2)}";
            }
            if (raw.Length == 7)
            {
                return $"{raw.Substring(0, 2)}-{raw.Substring(2, 1)} {raw.Substring(3, 3)}.{raw.Substring(6, 1)}";
            }
            return raw;
        }
        private static Pix ConvertBitmapToPix(Bitmap bitmap)
        {
            using (var stream = new MemoryStream())
            {
                bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Bmp);
                stream.Position = 0;
                return Pix.LoadFromMemory(stream.ToArray());
            }
        }

    }
}
