using System.Collections;

namespace LOGIC
{
    public class BinaryTree<T> : IEnumerable<T> where T : IComparable<T>
    {
        public TreeNode<T> Main { get; private set; }

        public void Insert(T data)
        {
            Main = InsertRec(Main, data);
        }

        private TreeNode<T> InsertRec(TreeNode<T> node, T data)
        {
            if (node == null) return new TreeNode<T>(data);

            if (data.CompareTo(node.Data) < 0)
                node.Left = InsertRec(node.Left, data);
            else
                node.Right = InsertRec(node.Right, data);

            return node;
        }

        public void PostOrderTraversal()
        {
            Console.WriteLine("\nPost-order traversal:");
            PostOrderRec(Main);
            Console.WriteLine();
        }

        private void PostOrderRec(TreeNode<T> node)
        {
            if (node != null)
            {
                PostOrderRec(node.Left);
                PostOrderRec(node.Right);
                Console.WriteLine(node.Data);
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return PostOrder(Main).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private IEnumerable<T> PostOrder(TreeNode<T> node)
        {
            if (node != null)
            {
                foreach (var v in PostOrder(node.Left)) yield return v;
                foreach (var v in PostOrder(node.Right)) yield return v;
                yield return node.Data;
            }
        }
    }
}
