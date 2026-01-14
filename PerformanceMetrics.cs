using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Dijkstra_Fibonaci_DIMACS
{
    /// <summary>
    /// Lớp để đo và lưu trữ các chỉ số hiệu suất cho các thao tác trên heap:
    /// Insert, Extract-Min và Decrease-Key. Ghi lại thời gian (ms) và số bước
    /// thực hiện cho từng loại thao tác, và cung cấp phương thức in ra báo cáo.
    /// </summary>
    public class PerformanceMetrics
    {
        // Đồng hồ đo thời gian cho từng loại thao tác
        private readonly Stopwatch insertStopwatch;
        private readonly Stopwatch extractMinStopwatch;
        private readonly Stopwatch decreaseKeyStopwatch;

        // Thời gian tích lũy (tính bằng mili-giây) cho mỗi loại thao tác
        private double insertTimeMs;
        private double extractMinTimeMs;
        private double decreaseKeyTimeMs;

        // Số bước (step counts) cho từng loại thao tác
        public int insertSteps { get; set; }
        public int extractMinSteps { get; set; }
        public int decreaseKeySteps { get; set; }

        /// <summary>
        /// Tổng thời gian (ms) đã tiêu tốn cho các lần Extract-Min.
        /// </summary>
        public double ExtractMinTimeMs
        {
            get { return extractMinTimeMs; }
            set { extractMinTimeMs = value; }
        }

        /// <summary>
        /// Tổng thời gian (ms) đã tiêu tốn cho các lần Decrease-Key.
        /// </summary>
        public double DecreaseKeyTimeMs
        {
            get { return decreaseKeyTimeMs; }
            set { decreaseKeyTimeMs = value; }
        }

        /// <summary>
        /// Tổng thời gian (ms) đã tiêu tốn cho các lần Insert.
        /// </summary>
        public double InsertTimeMs
        {
            get { return insertTimeMs; }
            set { insertTimeMs = value; }
        }

        /// <summary>
        /// Khởi tạo các stopwatch và đặt giá trị ban đầu cho các chỉ số.
        /// </summary>
        public PerformanceMetrics()
        {
            insertStopwatch = new Stopwatch();
            extractMinStopwatch = new Stopwatch();
            decreaseKeyStopwatch = new Stopwatch();
            insertTimeMs = 0;
            extractMinSteps = 0;
            decreaseKeySteps = 0;
        }

        /// <summary>
        /// Bắt đầu đo thời gian cho thao tác Insert.
        /// </summary>
        public void StartInsertTimer()
        {
            insertStopwatch.Start();
        }

        /// <summary>
        /// Dừng đo thời gian cho thao tác Insert, cộng thời gian vào tổng và reset đồng hồ.
        /// </summary>
        public void StopInsertTimer()
        {
            insertStopwatch.Stop();
            insertTimeMs += insertStopwatch.Elapsed.TotalMilliseconds;
            insertStopwatch.Reset();
        }

        /// <summary>
        /// Bắt đầu đo thời gian cho thao tác Extract-Min.
        /// </summary>
        public void StartExtractMinTimer()
        {
            extractMinStopwatch.Start();
        }

        /// <summary>
        /// Dừng đo thời gian cho thao tác Extract-Min, cộng thời gian vào tổng và reset đồng hồ.
        /// </summary>
        public void StopExtractMinTimer()
        {
            extractMinStopwatch.Stop();
            extractMinTimeMs += extractMinStopwatch.Elapsed.TotalMilliseconds;
            extractMinStopwatch.Reset();
        }

        /// <summary>
        /// Bắt đầu đo thời gian cho thao tác Decrease-Key.
        /// </summary>
        public void StartDecreaseKeyTimer()
        {
            decreaseKeyStopwatch.Start();
        }

        /// <summary>
        /// Dừng đo thời gian cho thao tác Decrease-Key, cộng thời gian vào tổng và reset đồng hồ.
        /// </summary>
        public void StopDecreaseKeyTimer()
        {
            decreaseKeyStopwatch.Stop();
            decreaseKeyTimeMs += decreaseKeyStopwatch.Elapsed.TotalMilliseconds;
            decreaseKeyStopwatch.Reset();
        }

        /// <summary>
        /// In ra các chỉ số hiệu suất đã thu thập được. Tham số `graph` là tuỳ chọn
        /// (không sử dụng trong hiện tại) nhưng được giữ để tương thích nếu cần in thêm thông tin đồ thị.
        /// </summary>
        public void PrintMetrics(Graph graph = null)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("           THỐNG KÊ HIỆU SUẤT");
            Console.WriteLine("========================================");
            Console.WriteLine("\n1. Extract-Min:");
            Console.WriteLine("Extract-Min Time (ms): " + extractMinTimeMs);
            Console.WriteLine("Extract-Min Steps: " + extractMinSteps);
            Console.WriteLine("\n2. Decrease-Key:");
            Console.WriteLine("Decrease-Key Time (ms): " + decreaseKeyTimeMs);
            Console.WriteLine("Decrease-Key Steps: " + decreaseKeySteps);
        }
    }
}
