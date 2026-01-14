using System;
using System.Collections.Generic;
using System.Text;

namespace Dijkstra_Fibonaci_DIMACS
{
    /// <summary>
    /// Đại diện cho một đồ thị có trọng số hướng sử dụng danh sách kề.
    /// Chỉ số đỉnh bắt đầu từ 1 nên mảng danh sách kề có kích thước verticesCount + 1.
    /// </summary>
    public class Graph
    {
        /// <summary>
        /// Số lượng đỉnh trong đồ thị.
        /// </summary>
        public int VerticesCount { get; private set; }

        /// <summary>
        /// Mảng danh sách kề; mỗi phần tử là danh sách các cạnh xuất phát từ đỉnh tương ứng.
        /// Chỉ số 0 có thể để trống tùy theo dữ liệu (đỉnh bắt đầu từ 1).
        /// </summary>
        public List<Edge>[] AdjacencyList { get; private set; }

        /// <summary>
        /// Khởi tạo một đồ thị mới với số đỉnh cho trước.
        /// Tạo mảng danh sách kề có độ dài verticesCount + 1 và khởi tạo từng danh sách rỗng.
        /// </summary>
        /// <param name="verticesCount">Số đỉnh của đồ thị (đếm từ 1..verticesCount).</param>
        public Graph(int verticesCount)
        {
            VerticesCount = verticesCount;
            AdjacencyList = new List<Edge>[verticesCount + 1]; // +1 vì đỉnh bắt đầu từ 1
            for (int i = 0; i <= verticesCount; i++)
            {
                AdjacencyList[i] = new List<Edge>();
            }
        }

        /// <summary>
        /// Thêm một cạnh có hướng từ <paramref name="source"/> tới <paramref name="target"/> với trọng số <paramref name="weight"/>.
        /// Cạnh được biểu diễn bằng đối tượng <see cref="Edge"/> và được thêm vào danh sách kề của đỉnh nguồn.
        /// </summary>
        /// <param name="source">Đỉnh nguồn (bắt đầu của cạnh).</param>
        /// <param name="target">Đỉnh đích (kết thúc của cạnh).</param>
        /// <param name="weight">Trọng số (chi phí) của cạnh.</param>
        public void AddEdge(int source, int target, double weight)
        {
            AdjacencyList[source].Add(new Edge(target, weight));
        }
    }
}
