using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace binary_search_trees
{
    class BSTree<T> : BinTree<T> where T : IComparable
    {  //root declared as protected in Parent Class – Binary Tree
        public BSTree()
        {
            root = null;
        }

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

        }

        public Boolean Contains(T item)
        {
            Boolean result = false;
            contains(item, root, ref result);
            return result;
        }

        private void contains(T item, Node<T> tree, ref Boolean result)
        {
            if (tree != null)
            {
                if (item.CompareTo(tree.Data) == 0)
                    result = true;
                else if (item.CompareTo(tree.Data) < 0)
                    contains(item, tree.Left, ref result);
                else if (item.CompareTo(tree.Data) > 0)
                    contains(item, tree.Right, ref result);
            }
        }

    }

}
