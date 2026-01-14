using System;
using System.Collections.Generic;
using System.Text;

namespace Dijkstra_Fibonaci_DIMACS
{
    /// <summary>
    /// Triển khai Fibonacci Heap cho kiểu generic <typeparamref name="T"/>.
    /// Lưu trữ các nút trong một hoặc nhiều cây được liên kết theo danh sách vòng
    /// (circular doubly-linked lists). Cung cấp các thao tác cơ bản: Insert, GetMin,
    /// ExtractMin, DecreaseKey, v.v.
    /// </summary>
    /// <typeparam name="T">Kiểu dữ liệu được lưu trong nút.</typeparam>
    public class FibonacciHeap<T>
    {
        private FHeapNode<T> minNode;
        private int nodeCount;
        private readonly Dictionary<T, FHeapNode<T>> nodeMap;
        private readonly PerformanceMetrics metrics;

        /// <summary>
        /// Trả về số lượng nút hiện có trong heap.
        /// </summary>
        /// <returns>Số nút (node count).</returns>
        public int GetNodeCount()
        {
            return nodeCount;
        }

        /// <summary>
        /// Kiểm tra xem heap có rỗng hay không.
        /// </summary>
        /// <returns>true nếu rỗng, ngược lại false.</returns>
        public bool IsEmpty()
        {
            return minNode == null;
        }

        /// <summary>
        /// Khởi tạo FibonacciHeap với đối tượng ghi số liệu hiệu suất.
        /// </summary>
        /// <param name="metrics">Đối tượng PerformanceMetrics để ghi thời gian/bước.</param>
        public FibonacciHeap(PerformanceMetrics metrics)
        {
            minNode = null;
            nodeCount = 0;
            nodeMap = new Dictionary<T, FHeapNode<T>>();
            this.metrics = metrics;
        }

        /// <summary>
        /// Chèn một phần tử mới với khóa tương ứng vào vòng gốc của heap.
        /// - Thêm node vào root list (danh sách vòng).
        /// - Cập nhật minNode nếu khóa nhỏ hơn hiện tại.
        /// - Tăng nodeCount và lưu tham chiếu vào nodeMap.
        /// </summary>
        /// <param name="value">Dữ liệu của nút.</param>
        /// <param name="key">Khóa/độ ưu tiên của nút.</param>
        public void Insert(T value, double key)
        {
            var newNode = new FHeapNode<T>(value, key);
            nodeMap[value] = newNode;
            metrics.InsertTimeMs++;
            if (minNode == null)
            {
                minNode = newNode;
            }
            else
            {
                newNode.Left = minNode;
                newNode.Right = minNode.Right;
                minNode.Right.Left = newNode;
                minNode.Right = newNode;
                if (newNode.Key < minNode.Key)
                {
                    minNode = newNode;
                }
            }
            nodeCount++;
        }

        /// <summary>
        /// Kiểm tra xem heap có chứa nút có dữ liệu bằng <paramref name="data"/> không.
        /// </summary>
        /// <param name="data">Giá trị cần kiểm tra.</param>
        /// <returns>true nếu tồn tại, ngược lại false.</returns>
        public bool Contains(T data)
        {
            return nodeMap.ContainsKey(data);
        }

        /// <summary>
        /// Lấy phần tử nhỏ nhất hiện tại mà không xóa nó khỏi heap.
        /// </summary>
        /// <returns>Cặp (value, key) của phần tử nhỏ nhất.</returns>
        /// <exception cref="InvalidOperationException">Nếu heap rỗng.</exception>
        public (T value, double key) GetMin()
        {
            if (minNode == null)
                throw new InvalidOperationException("Heap is empty");
            return (minNode.Data, minNode.Key);
        }

        /// <summary>
        /// Loại bỏ và trả về phần tử có khóa nhỏ nhất.
        /// Quy trình:
        /// - Ghi bước và bắt đầu đo thời gian (metrics).
        /// - Di chuyển tất cả con của min node vào root list.
        /// - Loại bỏ min node khỏi root list.
        /// - Nếu còn nút khác trong root list, gọi Consolidate để ghép các cây có cùng degree.
        /// - Cập nhật nodeMap, nodeCount và dừng đo thời gian.
        /// </summary>
        /// <returns>Cặp (value, key) của phần tử bị loại bỏ.</returns>
        /// <exception cref="InvalidOperationException">Nếu heap rỗng.</exception>
        public (T value, double key) ExtractMin()
        {
            if (minNode == null)
                throw new InvalidOperationException("Heap is empty");
            metrics.extractMinSteps++;
            metrics.StartExtractMinTimer();
            var min = minNode;
            var result = (min.Data, min.Key);
            nodeMap.Remove(min.Data);
            if (min.Child != null)
            {
                var child = min.Child;
                do
                {
                    var nextChild = child.Right;
                    child.Parent = null;
                    child.Left = minNode;
                    child.Right = minNode.Right;
                    minNode.Right.Left = child;
                    minNode.Right = child;
                    child = nextChild;
                } while (child != min.Child);
            }
            min.Left.Right = min.Right;
            min.Right.Left = min.Left;
            if (min == min.Right)
            {
                minNode = null;
            }
            else
            {
                minNode = min.Right;
                Consolidate();
            }
            nodeMap.Remove(min.Data);
            nodeCount--;
            metrics.StopExtractMinTimer();
            return result;
        }

        /// <summary>
        /// Giảm khóa của nút chứa giá trị <paramref name="value"/> xuống <paramref name="newKey"/>.
        /// 
        /// Hành vi chi tiết:
        /// - Tìm nút trong nodeMap; nếu không tồn tại ném KeyNotFoundException.
        /// - Nếu newKey lớn hơn khóa hiện tại ném ArgumentException.
        /// - Ghi bước và bắt đầu đo thời gian (metrics).
        /// - Cập nhật khóa; nếu sau khi giảm khóa nút nhỏ hơn cha của nó thì:
        ///   - Thực hiện Cut để tách nút ra khỏi cây con của cha và thêm vào root list.
        ///   - Gọi CascadingCut để xử lý đánh dấu (mark) lên các nút cha nếu cần.
        /// - Nếu khóa mới nhỏ hơn minNode.Key thì cập nhật minNode.
        /// - Dừng đo thời gian.
        /// 
        /// Lưu ý: Phương thức chỉ thay đổi cấu trúc heap, không thay đổi số lượng nút.
        /// </summary>
        /// <param name="value">Dữ liệu của nút cần giảm khóa.</param>
        /// <param name="newKey">Khóa mới (phải nhỏ hơn hoặc bằng khóa hiện tại).</param>
        /// <exception cref="KeyNotFoundException">Nếu không tìm thấy node chứa value.</exception>
        /// <exception cref="ArgumentException">Nếu newKey lớn hơn khóa hiện tại.</exception>
        public void DecreaseKey(T value, double newKey)
        {
            if (!nodeMap.ContainsKey(value))
                throw new KeyNotFoundException("Node not found in heap");
            var node = nodeMap[value];
            if (newKey > node.Key)
                throw new ArgumentException("New key is greater than current key");
            metrics.decreaseKeySteps++;
            metrics.StartDecreaseKeyTimer();
            node.Key = newKey;
            var parent = node.Parent;
            if (parent != null && node.Key < parent.Key)
            {
                Cut(node, parent);
                CascadingCut(parent);
            }
            if (node.Key < minNode.Key)
            {
                minNode = node;
            }
            metrics.StopDecreaseKeyTimer();
        }

        /// <summary>
        /// Tách một nút ra khỏi cây con của parent và thêm nút đó vào root list.
        /// Cập nhật degree của parent và reset mark của node.
        /// </summary>
        /// <param name="node">Nút cần tách.</param>
        /// <param name="parent">Cha hiện tại của nút.</param>
        public void Cut(FHeapNode<T> node, FHeapNode<T> parent)
        {
            if (node.Right == node)
            {
                parent.Child = null;
            }
            else
            {
                node.Right.Left = node.Left;
                node.Left.Right = node.Right;
                if (parent.Child == node)
                {
                    parent.Child = node.Right;
                }
            }
            parent.Degree--;
            node.Left = minNode;
            node.Right = minNode.Right;
            minNode.Right.Left = node;
            minNode.Right = node;

            node.Parent = null;
            node.Mark = false;
        }

        /// <summary>
        /// Thực hiện cascading cut: nếu nút chưa được mark thì đánh mark,
        /// nếu đã mark thì cắt nút ra và tiếp tục đệ quy lên cha của nó.
        /// </summary>
        /// <param name="node">Nút bắt đầu (thường là cha của node vừa bị cut).</param>
        public void CascadingCut(FHeapNode<T> node)
        {
            var parent = node.Parent;
            if (parent != null)
            {
                if (!node.Mark)
                {
                    node.Mark = true;
                }
                else
                {
                    Cut(node, parent);
                    CascadingCut(parent);
                }
            }
        }

        /// <summary>
        /// Hợp nhất các cây trong root list sao cho không có hai cây cùng degree.
        /// Dùng bảng theo degree để ghép các cây (Link) khi cần.
        /// </summary>
        public void Consolidate()
        {
            int arraySize = ((int)Math.Floor(Math.Log(nodeCount) * (1.0 / Math.Log((1.0 + Math.Sqrt(5)) / 2.0)))) + 1;
            var degreeTable = new FHeapNode<T>[arraySize];
            var nodes = new List<FHeapNode<T>>();
            var current = minNode;
            if (current != null)
            {
                do
                {
                    nodes.Add(current);
                    current = current.Right;
                } while (current != minNode);
            }
            foreach (var node in nodes)
            {
                var x = node;
                int d = x.Degree;
                while (degreeTable[d] != null)
                {
                    var y = degreeTable[d];
                    if (x.Key > y.Key)
                    {
                        var temp = x;
                        x = y;
                        y = temp;
                    }
                    Link(y, x);
                    degreeTable[d] = null;
                    d++;
                }
                degreeTable[d] = x;
            }
            minNode = null;
            foreach (var entry in degreeTable)
            {
                if (entry != null)
                {
                    if (minNode == null)
                    {
                        minNode = entry;
                        minNode.Left = minNode;
                        minNode.Right = minNode;
                    }
                    else
                    {
                        entry.Left = minNode;
                        entry.Right = minNode.Right;
                        minNode.Right.Left = entry;
                        minNode.Right = entry;
                        if (entry.Key < minNode.Key)
                        {
                            minNode = entry;
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Ghép cây có gốc y vào cây có gốc x (làm y thành con của x).
        /// Cập nhật liên kết vòng, parent, degree và đánh lại mark = false cho y.
        /// </summary>
        /// <param name="y">Rễ của cây sẽ được ghép vào (sẽ trở thành con).</param>
        /// <param name="x">Rễ của cây đích (sẽ là cha mới).</param>
        private void Link(FHeapNode<T> y, FHeapNode<T> x)
        {
            y.Left.Right = y.Right;
            y.Right.Left = y.Left;
            y.Parent = x;
            if (x.Child == null)
            {
                x.Child = y;
                y.Left = y;
                y.Right = y;
            }
            else
            {
                y.Left = x.Child;
                y.Right = x.Child.Right;
                x.Child.Right.Left = y;
                x.Child.Right = y;
            }
            x.Degree++;
            y.Mark = false;
        }
    }
}
