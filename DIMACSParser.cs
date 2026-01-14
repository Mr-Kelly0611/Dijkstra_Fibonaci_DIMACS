using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Dijkstra_Fibonaci_DIMACS
{
    /// <summary>
    /// Trình phân tích (parser) định dạng DIMACS (dạng cạnh 'a' và metadata 'p') để
    /// xây dựng đối tượng <see cref="Graph"/>.
    /// 
    /// Hỗ trợ:
    /// - Bỏ qua dòng chú thích bắt đầu bằng 'c'.
    /// - Đọc metadata dòng bắt đầu bằng 'p' để lấy số đỉnh và số cạnh (nếu có).
    /// - Đọc các dòng cạnh bắt đầu bằng 'a' với dạng: a <source> <target> <weight>.
    /// - In tiến độ đọc file theo số dòng / số cạnh để dễ giám sát file lớn.
    /// </summary>
    public class DIMACSParser
    {
        /// <summary>
        /// Đọc file DIMACS tại đường dẫn <paramref name="filePath"/> và trả về một Graph.
        /// Trả về null nếu có lỗi khi đọc hoặc phân tích file.
        /// </summary>
        /// <param name="filePath">Đường dẫn tới file DIMACS.</param>
        /// <returns>Đồ thị được tạo từ file, hoặc null nếu lỗi.</returns>
        public static Graph ParseGraph(string filePath)
        {
            Graph graph = null;
            int vertices = 0;
            int edges = 0;
            int actualEdges = 0;

            try
            {
                Console.WriteLine($"Đang đọc file: {filePath}");
                FileInfo fileInfo = new FileInfo(filePath);
                Console.WriteLine($"Kích thước file: {fileInfo.Length / (1024.0 * 1024.0):F2} MB");

                // Mở file và đọc từng dòng tuần tự (thích hợp cho file lớn)
                using (var reader = new StreamReader(filePath))
                {
                    string line;
                    int lineCount = 0;

                    while ((line = reader.ReadLine()) != null)
                    {
                        lineCount++;

                        // Dòng chú thích bắt đầu bằng 'c' -> bỏ qua
                        if (line.StartsWith("c"))
                        {
                            continue;
                        }
                        // Dòng metadata bắt đầu bằng 'p' -> đọc số đỉnh và số cạnh
                        else if (line.StartsWith("p"))
                        {
                            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length >= 4)
                            {
                                vertices = int.Parse(parts[2]);
                                edges = int.Parse(parts[3]);
                                graph = new Graph(vertices);
                                Console.WriteLine($"Đồ thị: {vertices} đỉnh, {edges} cạnh (theo metadata)");
                            }
                        }
                        // Dòng cạnh bắt đầu bằng 'a' -> thêm cạnh vào đồ thị
                        else if (line.StartsWith("a"))
                        {
                            if (graph == null)
                                throw new InvalidDataException("Thiếu thông tin về đồ thị");

                            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length >= 4)
                            {
                                int source = int.Parse(parts[1]);
                                int target = int.Parse(parts[2]);
                                double weight = double.Parse(parts[3]);

                                // Thêm cạnh có hướng (source -> target) với trọng số weight
                                graph.AddEdge(source, target, weight);
                                actualEdges++;

                                // In tiến độ theo số cạnh đã đọc (mỗi 1.000.000 cạnh)
                                if (actualEdges % 1000000 == 0)
                                {
                                    Console.WriteLine($"  Đã đọc {actualEdges} cạnh...");
                                }
                            }
                        }

                        // In tiến độ theo số dòng đã xử lý (mỗi 100.000 dòng) để giám sát IO
                        if (lineCount % 100000 == 0)
                        {
                            Console.WriteLine($"  Đã xử lý {lineCount} dòng...");
                        }
                    }

                    // Hoàn tất đọc file, in báo cáo tóm tắt
                    Console.WriteLine($"Hoàn thành: {actualEdges} cạnh thực tế đã đọc");
                    if (edges > 0 && actualEdges != edges)
                    {
                        Console.WriteLine($"Lưu ý: Số cạnh thực tế ({actualEdges}) khác metadata ({edges})");
                    }
                }
                return graph;
            }
            catch (Exception ex)
            {
                // Bắt và in lỗi khi đọc/phân tích file, trả về null để báo lỗi cho caller
                Console.WriteLine($"Lỗi khi đọc file: {ex.Message}");
                return null;
            }
        }
    }
}
