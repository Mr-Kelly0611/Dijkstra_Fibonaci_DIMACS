using System;
using System.Collections.Generic;
using System.Text;

namespace Dijkstra_Fibonaci_DIMACS
{
    /// <summary>
    /// Đại diện cho một nút trong Fibonacci Heap.
    /// Lưu trữ dữ liệu generic, khóa (độ ưu tiên), và các liên kết đến
    /// nút cha, con, và hai nút lá (danh sách vòng trái/phải).
    /// </summary>
    /// <typeparam name="T">Kiểu dữ liệu được lưu trong nút.</typeparam>
    public class FHeapNode<T>
    {
        /// <summary>
        /// Dữ liệu người dùng được lưu trong nút.
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// Khóa (giá trị so sánh / độ ưu tiên) của nút.
        /// </summary>
        public double Key { get; set; }

        /// <summary>
        /// Tham chiếu đến nút cha trong cây con của Fibonacci Heap.
        /// </summary>
        public FHeapNode<T> Parent { get; set; }

        /// <summary>
        /// Tham chiếu đến một nút con bất kỳ (đầu danh sách con vòng) của nút này.
        /// </summary>
        public FHeapNode<T> Child { get; set; }

        /// <summary>
        /// Con trỏ trái trong danh sách vòng của các nút cùng cấp.
        /// </summary>
        public FHeapNode<T> Left { get; set; }

        /// <summary>
        /// Con trỏ phải trong danh sách vòng của các nút cùng cấp.
        /// </summary>
        public FHeapNode<T> Right { get; set; }

        /// <summary>
        /// Số lượng con (degree) của nút.
        /// </summary>
        public int Degree { get; set; }

        /// <summary>
        /// Cờ mark dùng trong thuật toán decrease-key / cut.
        /// Nếu true => nút đã mất một con kể từ khi được ghép vào một nút khác.
        /// </summary>
        public bool Mark { get; set; }

        /// <summary>
        /// Tạo một nút mới với dữ liệu và khóa cho trước.
        /// Khởi tạo các con trỏ Left và Right trỏ vào chính nút này (danh sách vòng một phần tử).
        /// </summary>
        /// <param name="data">Dữ liệu lưu trong nút.</param>
        /// <param name="key">Khóa (độ ưu tiên) của nút.</param>
        public FHeapNode(T data, double key)
        {
            Data = data;
            Key = key;
            Left = this;
            Right = this;
        }
    }
}