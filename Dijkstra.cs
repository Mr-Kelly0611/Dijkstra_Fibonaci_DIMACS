using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Dijkstra_Fibonaci_DIMACS
{
    /// <summary>
    /// Cài đặt thuật toán Dijkstra để tìm đường đi ngắn nhất trên đồ thị trọng số không âm.
    /// Trả về mảng khoảng cách, mảng tiền nhiệm (predecessors) và đối tượng PerformanceMetrics để thu thập số liệu hiệu suất.
    /// </summary>
    public class Dijkstra
    {
        /// <summary>
        /// Tìm các đường đi ngắn nhất từ đỉnh nguồn đến tất cả các đỉnh (hoặc tối đa <paramref name="maxNodes"/> đỉnh đã xử lý).
        /// 
        /// Thuật toán:
        /// - Sử dụng Fibonacci Heap để quản lý các đỉnh còn chờ xử lý (chìa khóa = khoảng cách tạm thời).
        /// - Khởi tạo khoảng cách bằng vô cùng, khoảng cách nguồn = 0.
        /// - Lặp: lấy đỉnh có khoảng cách tạm thời nhỏ nhất (ExtractMin).
        /// - Cập nhật các cạnh kề; khi tìm được khoảng cách nhỏ hơn, cập nhật distances và predecessors,
        ///   nếu đỉnh đã có trong heap thì dùng DecreaseKey, nếu chưa thì Insert.
        /// - Thu thập số liệu thời gian và bước thông qua đối tượng PerformanceMetrics.
        /// </summary>
        /// <param name="graph">Đồ thị chứa danh sách kề và số đỉnh.</param>
        /// <param name="source">Đỉnh nguồn (bắt đầu).</param>
        /// <param name="maxNodes">Số đỉnh tối đa được xử lý (mặc định là int.MaxValue để xử lý hết).</param>
        /// <returns>
        /// Tuple gồm:
        /// - distances: mảng khoảng cách từ nguồn tới từng đỉnh (index từ 0..n),
        /// - predecessors: mảng tiền nhiệm để truy vết đường đi,
        /// - metrics: PerformanceMetrics chứa số liệu thời gian và bước thao tác trên heap.
        /// </returns>
        public static (double[] distances, int[] predecessors, PerformanceMetrics metrics)
            FindShortestPaths(Graph graph, int source, int maxNodes = int.MaxValue)
        {
            var metrics = new PerformanceMetrics();

            int n = graph.VerticesCount;
            double[] distances = new double[n + 1];
            int[] predecessors = new int[n + 1];
            bool[] visited = new bool[n + 1];

            // Khởi tạo khoảng cách và tiền nhiệm
            for (int i = 0; i <= n; i++)
            {
                distances[i] = double.MaxValue;
                predecessors[i] = -1;
            }
            distances[source] = 0;

            // Khởi tạo heap với tracking
            var heap = new FibonacciHeap<int>(metrics);
            heap.Insert(source, 0);

            int processedNodes = 0;

            // Vòng lặp chính: xử lý các đỉnh theo thứ tự khoảng cách tăng dần
            while (!heap.IsEmpty() && processedNodes < maxNodes)
            {
                var (currentVertex, currentDistance) = heap.ExtractMin();

                // Bỏ qua bản ghi lỗi thời (khi khoảng cách trong heap lớn hơn khoảng cách đã lưu)
                if (currentDistance > distances[currentVertex])
                    continue;

                visited[currentVertex] = true;
                processedNodes++;

                // Duyệt các đỉnh kề và cập nhật khoảng cách tạm thời
                foreach (var edge in graph.AdjacencyList[currentVertex])
                {
                    if (visited[edge.Target])
                        continue;

                    double newDistance = distances[currentVertex] + edge.Weight;

                    if (newDistance < distances[edge.Target])
                    {
                        distances[edge.Target] = newDistance;
                        predecessors[edge.Target] = currentVertex;

                        if (heap.Contains(edge.Target))
                        {
                            heap.DecreaseKey(edge.Target, newDistance);
                        }
                        else
                        {
                            heap.Insert(edge.Target, newDistance);
                        }
                    }
                }

                // In tiến độ mỗi 10000 đỉnh (tuỳ chọn)
                if (processedNodes % 10000 == 0)
                {
                    Console.WriteLine($"  Đã xử lý {processedNodes} đỉnh, heap size: {heap.GetNodeCount()}");
                }
            }
            return (distances, predecessors, metrics);
        }

        /// <summary>
        /// Xây đường đi từ mảng predecessors tới đích <paramref name="target"/>.
        /// Nếu không tồn tại tiền nhiệm (predecessors[target] == -1) trả về danh sách rỗng.
        /// </summary>
        /// <param name="predecessors">Mảng tiền nhiệm trả về từ thuật toán Dijkstra.</param>
        /// <param name="target">Đỉnh đích cần truy vết đường đi.</param>
        /// <returns>Danh sách các đỉnh theo thứ tự từ nguồn đến đích.</returns>
        public static List<int> GetPath(int[] predecessors, int target)
        {
            var path = new List<int>();

            if (predecessors[target] == -1)
                return path;

            int current = target;
            while (current != -1)
            {
                path.Add(current);
                current = predecessors[current];
            }

            path.Reverse();
            return path;
        }

        /// <summary>
        /// Phân tích và in chi tiết các cạnh trên đường đi (nếu có).
        /// - In tổng chi phí theo mảng distances.
        /// - Duyệt các cạnh liên tiếp trong đường đi và in trọng số từng cạnh.
        /// </summary>
        /// <param name="graph">Đồ thị để tra trọng số cạnh.</param>
        /// <param name="path">Danh sách đỉnh biểu diễn đường đi (theo thứ tự).</param>
        /// <param name="distances">Mảng khoảng cách tính bởi Dijkstra.</param>
        public static void AnalyzePath(Graph graph, List<int> path, double[] distances)
        {
            if (path == null || path.Count == 0)
            {
                Console.WriteLine("Không có đường đi");
                return;
            }

            Console.WriteLine($"\nPhân tích đường đi (dài {path.Count} đỉnh):");
            Console.WriteLine($"Tổng chi phí: {distances[path.Last()]}");

            double totalWeight = 0;
            for (int i = 0; i < path.Count - 1; i++)
            {
                int from = path[i];
                int to = path[i + 1];

                // Tìm cạnh từ -> to trong danh sách kề của đỉnh from
                var edge = graph.AdjacencyList[from].FirstOrDefault(e => e.Target == to);
                if (edge != null)
                {
                    totalWeight += edge.Weight;
                    Console.WriteLine($"  {from} -> {to}: {edge.Weight}");
                }
            }

            Console.WriteLine($"Tổng kiểm tra: {totalWeight}");
        }
    }
}
