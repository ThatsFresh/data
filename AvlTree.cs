using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace binary_search_trees
{
    internal class AvlTree<T> : BSTree<T> where T : IComparable
    {
        public void InsertItem(T item)
        {
            insertItem(item, ref root);
        }
        private void insertItem(T item, ref Node<T> tree)
        {
            if (tree == null)
                tree = new Node<T>(item);

            else if (item.CompareTo(tree.Data) < 0)
                insertItem(item, ref tree.Left);

            else if (item.CompareTo(tree.Data) > 0)
                insertItem(item, ref tree.Right);

            tree.BalanceFactor = height(tree.Left) - height(tree.Right);
            if (tree.BalanceFactor <= -2)
                rotateLeft(ref tree);
            if (tree.BalanceFactor >= 2)
                rotateRight(ref tree);
        }
        private void rotateLeft(ref Node<T> tree)
        {
            if (tree.Right != null)
            {
                if (tree.Right.BalanceFactor > 0)  //double rotate
                    rotateRight(ref tree.Right);
            }
            
            Node<T> oldnode = tree;
            Node<T> newnode = tree.Right;
            oldnode.Right = newnode.Left;
            newnode.Left = oldnode; 
            tree = newnode;
            newnode = null;
        }
        private void rotateRight(ref Node<T> tree)
        {
            if(tree.Left != null)
            {
                if (tree.Left.BalanceFactor > 0)
                    rotateLeft(ref tree.Left);
            }
           
            Node<T> oldnode = tree;
            Node<T> newnode = tree.Left;
            oldnode.Right = newnode.Right;
            newnode.Right = oldnode;
            tree = newnode;
            newnode = null;
        }
    }
}
