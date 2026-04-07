using Newtonsoft.Json;
using System.IO;

namespace Doan_BDCLPM.Utilities
{
    public static class TestDataHelper
    {
        /// <summary>
        /// Đọc file JSON từ thư mục TestData.
        /// Ví dụ: ReadJson("orderData.json")
        /// </summary>
        public static dynamic ReadJson(string fileName)
        {
            // Tìm file từ thư mục gốc project (đi lên từ bin/Debug/netX.X)
            var basePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "..", "..",   // từ bin/Debug/net8.0 lên project root
                "TestData",
                fileName
            );

            if (!File.Exists(basePath))
            {
                // Thử đường dẫn thay thế (chạy từ project root)
                basePath = Path.Combine("TestData", fileName);
            }

            var json = File.ReadAllText(basePath);
            return JsonConvert.DeserializeObject<dynamic>(json);
        }
    }
}