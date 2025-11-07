using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace binary_search_trees
{
    class BinTree<T> where T : IComparable
    {
        protected Node<T> root;
        public BinTree()  //creates an empty tree
        {
            root = null;
        }
        public BinTree(Node<T> node)  //creates a tree with node as the root
        {
            root = node;
        }

        //InOrder
        public void InOrder(ref string buffer)
        {
            //Reference to a buffer that stores the traversal results
            inOrder(root, ref buffer);
        }

        private void inOrder(Node<T> tree, ref string buffer)
        {
            if (tree != null)
            {
                inOrder(tree.Left, ref buffer);
                buffer += tree.Data.ToString() +",";
                inOrder(tree.Right, ref buffer);
            }
        }

        //PreOrder
        public void PreOrder(ref string buffer)
        {
            //Reference to a buffer that stores the traversal results
            preOrder(root, ref buffer);
        }

        private void preOrder(Node<T> tree, ref string buffer)
        {
            if (tree != null)
            {
                buffer += tree.Data.ToString() + ",";
                preOrder(tree.Left, ref buffer);
                preOrder(tree.Right, ref buffer);
            }
        }

        //PostOrder

        public void PostOrder(ref string buffer)
        {
            //Reference to a buffer that stores the traversal results
            postOrder(root, ref buffer);
        }

        private void postOrder(Node<T> tree, ref string buffer)
        {
            if (tree != null)
            {
                postOrder(tree.Left, ref buffer);
                postOrder(tree.Right, ref buffer);
                buffer += tree.Data.ToString() + ",";
            }
        }

        public int Height()
        //Return the max level of the tree
        {
            return height(root);
        }

        protected int height(Node<T> tree)
        {
            if (tree != null)
            {
                // work out height of left and right subtrees and add 1 to the greater of the 2
                return Math.Max(height(tree.Left), height(tree.Right)) + 1;
            }
            else
            {
                // return -1 for empty node so it will be guarenteed to be less in the comaprison above
                return 0;
            }

        }

        public int Count()
        //Return the number of nodes in the tree
        {
            int result = 0;
            count(root, ref result);
            return result;
        }

        private void count(Node<T> tree, ref int output)
        {
            if (tree != null)
            {
                output += 1;
                count(tree.Left, ref output);
                count(tree.Right, ref output);
            }
        }

    }
}
