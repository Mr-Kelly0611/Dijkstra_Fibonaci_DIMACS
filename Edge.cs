using System;
using System.Collections.Generic;
using System.Text;

namespace Dijkstra_Fibonaci_DIMACS
{
    /// <summary>
    /// Đại diện cho một cung (cạnh) có hướng trong đồ thị.
    /// Lưu trữ đỉnh đích (Target) và trọng số (Weight) của cạnh.
    /// </summary>
    public class Edge
    {
        /// <summary>
        /// Chỉ số đỉnh đích mà cạnh hướng tới.
        /// </summary>
        public int Target { get; set; }

        /// <summary>
        /// Trọng số (chi phí) của cạnh.
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// Tạo một cạnh mới với đỉnh đích và trọng số cho trước.
        /// </summary>
        /// <param name="target">Đỉnh đích (Target).</param>
        /// <param name="weight">Trọng số (Weight) của cạnh.</param>
        public Edge(int target, double weight)
        {
            Target = target;
            Weight = weight;
        }
    }
}
