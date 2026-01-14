using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Dijkstra_Fibonaci_DIMACS
{
    /// <summary>
    /// Điểm vào (entry point) của chương trình mẫu chạy Dijkstra sử dụng Fibonacci Heap.
    /// Chịu trách nhiệm:
    /// - đọc đồ thị từ file DIMACS,
    /// - chạy thuật toán Dijkstra từ một đỉnh nguồn,
    /// - tổng hợp và in các thống kê/kết quả (khoảng cách, đường đi, metrics).
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Hàm chính của chương trình.
        /// Quy trình:
        /// 1. Thiết lập encoding đầu ra.
        /// 2. Đọc cấu hình (đường dẫn file, đỉnh nguồn/đích, giới hạn số đỉnh xử lý).
        /// 3. Kiểm tra tồn tại file và phân tích đồ thị (DIMACSParser).
        /// 4. Chạy Dijkstra và thu thập metrics.
        /// 5. Hiển thị mẫu khoảng cách, đường đi đến đỉnh đích (nếu có) và thống kê hiệu suất.
        /// </summary>
        static void Main(string[] args)
        {
            // Bật UTF-8 để in tiếng Việt đúng
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== DIJKSTRA VỚI FIBONACCI HEAP - ĐO LƯỜNG HIỆU SUẤT ===");

            // Cấu hình (tùy chỉnh theo nhu cầu)
            string filePath = "USA-road-d.USA.gr";
            int sourceNode = 1;
            int targetNode = 1000; // Ví dụ đích để hiển thị đường đi
            int maxNodesToProcess = 50000; // Giới hạn số đỉnh để test/benchmark

            // Kiểm tra file đầu vào
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Không tìm thấy file: {filePath}");
            }

            // Đọc và phân tích đồ thị từ file DIMACS
            Console.WriteLine("\n[1] ĐANG ĐỌC VÀ PHÂN TÍCH ĐỒ THỊ...");
            var graph = DIMACSParser.ParseGraph(filePath);

            if (graph == null)
            {
                Console.WriteLine("Không thể đọc đồ thị.");
                return;
            }

            // Chạy Dijkstra từ đỉnh nguồn
            Console.WriteLine($"\n[2] ĐANG CHẠY DIJKSTRA TỪ ĐỈNH {sourceNode}...");
            Console.WriteLine($"    (Giới hạn xử lý {maxNodesToProcess} đỉnh đầu tiên)");

            var (distances, predecessors, dijkstraMetrics) =
                Dijkstra.FindShortestPaths(graph, sourceNode, maxNodesToProcess);

            // Tổng hợp metrics (hiện tại chỉ copy từ dijkstraMetrics sang một đối tượng mới)
            var combinedMetrics = CombineMetrics(dijkstraMetrics, graph);

            // Hiển thị kết quả và thống kê
            Console.WriteLine($"\n[3] KẾT QUẢ:");

            // Hiển thị khoảng cách đến một số đỉnh mẫu
            DisplaySampleDistances(distances, sourceNode, 10, graph.VerticesCount);

            // Tìm và hiển thị đường đi tới đích mẫu nếu tồn tại
            if (targetNode <= graph.VerticesCount && distances[targetNode] < double.MaxValue)
            {
                var path = Dijkstra.GetPath(predecessors, targetNode);
                Console.WriteLine($"\nĐường đi từ {sourceNode} đến {targetNode}:");
                Console.WriteLine($"  Khoảng cách: {distances[targetNode]}");
                Console.WriteLine($"  Số đỉnh: {path.Count}");

                // Nếu đường đi ngắn thì in chi tiết, nếu dài thì in tóm tắt hai đầu
                if (path.Count <= 20)
                {
                    Console.WriteLine($"  Chi tiết: {string.Join(" -> ", path)}");
                }
                else
                {
                    Console.WriteLine($"  Chi tiết: {string.Join(" -> ", path.Take(5))} ... {string.Join(" -> ", path.Skip(path.Count - 5))}");
                }

                // Phân tích chi tiết các cạnh trên đường đi
                Dijkstra.AnalyzePath(graph, path, distances);
            }
            else if (targetNode <= graph.VerticesCount)
            {
                Console.WriteLine($"\nKhông có đường đi từ {sourceNode} đến {targetNode}");
            }

            // In thống kê hiệu suất (do CombineMetrics trả về PerformanceMetrics)
            combinedMetrics.PrintMetrics(graph);

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }

        /// <summary>
        /// Tổng hợp (merge) các số liệu performance từ Dijkstra sang một đối tượng mới.
        /// Hiện tại chỉ copy các bộ đếm bước và thời gian để dễ in báo cáo cuối cùng.
        /// </summary>
        /// <param name="dijkstraMetrics">Metrics thu được trong quá trình chạy Dijkstra.</param>
        /// <param name="graph">Đồ thị (không được sử dụng trực tiếp trong hàm hiện tại).</param>
        /// <returns>Đối tượng PerformanceMetrics mới chứa các giá trị được copy.</returns>
        static PerformanceMetrics CombineMetrics(
            PerformanceMetrics dijkstraMetrics,
            Graph graph)
        {
            var combined = new PerformanceMetrics();

            // Copy các bộ đếm bước 
            combined.insertSteps = dijkstraMetrics.insertSteps;
            combined.extractMinSteps = dijkstraMetrics.extractMinSteps;
            combined.decreaseKeySteps = dijkstraMetrics.decreaseKeySteps;

            // Copy các thời gian đo (ms)
            combined.InsertTimeMs = dijkstraMetrics.InsertTimeMs;
            combined.ExtractMinTimeMs = dijkstraMetrics.ExtractMinTimeMs;
            combined.DecreaseKeyTimeMs = dijkstraMetrics.DecreaseKeyTimeMs;

            return combined;
        }

        /// <summary>
        /// Hiển thị mẫu khoảng cách từ đỉnh nguồn tới một số đỉnh đầu tiên và in một vài thống kê cơ bản.
        /// - In giá trị khoảng cách cho N đỉnh đầu.
        /// - Tính số đỉnh có thể tiếp cận, khoảng cách trung bình và khoảng cách lớn nhất.
        /// </summary>
        /// <param name="distances">Mảng khoảng cách trả về từ Dijkstra.</param>
        /// <param name="source">Đỉnh nguồn.</param>
        /// <param name="count">Số đỉnh mẫu muốn hiển thị.</param>
        /// <param name="maxVertices">Số đỉnh tối đa (graph.VerticesCount).</param>
        static void DisplaySampleDistances(double[] distances, int source, int count, int maxVertices)
        {
            Console.WriteLine($"\nKhoảng cách từ đỉnh {source} đến {count} đỉnh đầu tiên:");

            int displayCount = Math.Min(count, maxVertices);
            for (int i = 1; i <= displayCount; i++)
            {
                if (distances[i] < double.MaxValue)
                {
                    Console.WriteLine($"  {i}: {distances[i]:F2}");
                }
                else
                {
                    Console.WriteLine($"  {i}: ∞ (không đến được)");
                }
            }

            // Tính thống kê cơ bản trên toàn bộ đồ thị
            int reachable = 0;
            double maxDistance = 0;
            double totalDistance = 0;

            for (int i = 1; i <= maxVertices && i < distances.Length; i++)
            {
                if (distances[i] < double.MaxValue)
                {
                    reachable++;
                    totalDistance += distances[i];
                    if (distances[i] > maxDistance)
                        maxDistance = distances[i];
                }
            }

            Console.WriteLine($"\nThống kê:");
            Console.WriteLine($"  Số đỉnh có thể đến được: {reachable}/{maxVertices} ({(double)reachable / maxVertices:P2})");
            if (reachable > 0)
            {
                Console.WriteLine($"  Khoảng cách trung bình: {totalDistance / reachable:F2}");
                Console.WriteLine($"  Khoảng cách lớn nhất: {maxDistance:F2}");
            }
        }
    }
}
