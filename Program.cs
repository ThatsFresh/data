using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace binary_search_trees
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Node<int> introotnode = new Node<int>(4);
            Node<int> Node2 = new Node<int>(2);
            Node<int> Node6 = new Node<int>(6);
            Node<int> Node5 = new Node<int>(5);
            Node<int> Node7 = new Node<int>(7);
            Node<int> Node8 = new Node<int>(8);

            introotnode.Left = Node2;
            introotnode.Right = Node6;
            Node6.Left = Node5;
            Node6.Right = Node7;  
            Node7.Right = Node8;

            BinTree<int> avlTree = new BinTree<int>(introotnode);

           
            //creating powerpoint tree

            Node<string> rootnode = new Node<string>("A");
            Node<string> nodeB = new Node<string>("B");
            Node<string> nodeC = new Node<string>("C");
            Node<string> nodeD = new Node<string>("D");
            Node<string> nodeE = new Node<string>("E");
            Node<string> nodeF = new Node<string>("F");
            Node<string> nodeG = new Node<string>("G");
            Node<string> nodeH = new Node<string>("H");

            rootnode.Left = nodeB;
            nodeB.Left = nodeD;
            nodeB.Right = nodeE;
            nodeE.Right = nodeH;
            rootnode.Right = nodeC;
            nodeC.Left = nodeF;
            nodeC.Right = nodeG;

            // create a BinTree with root = rootnode
            BinTree<string> mytree = new BinTree<string>(rootnode);


            // traverse tests
            string buffer = "";
            mytree.InOrder(ref buffer); ;
            Console.WriteLine("in-order visit of BinTree " + buffer);

            buffer = "";
            mytree.PreOrder(ref buffer);
            Console.WriteLine("pre-order visit of BinTree " + buffer);


            buffer = "";
            mytree.PostOrder(ref buffer);
            Console.WriteLine("post-order visit of BinTree " + buffer);

            Console.WriteLine("BinTree height = " + mytree.Height().ToString());
            Console.WriteLine("BinTree count = " + mytree.Count().ToString());

            // compareTo Tests bc i have no idea what the numbers mean half the tim
            Console.WriteLine("B compared to A = " + nodeB.Data.CompareTo(rootnode.Data));
            Console.WriteLine("B compared to C = " + nodeB.Data.CompareTo(nodeC.Data));
            Console.WriteLine("B compared to B = " + nodeB.Data.CompareTo(nodeB.Data));


            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();



            //create BSTree
            BSTree<string> myBSTree = new BSTree<string>();

            //inserted items to make wikipedia example 
            myBSTree.InsertItem("F");
            myBSTree.InsertItem("B");
            myBSTree.InsertItem("A");
            myBSTree.InsertItem("D");
            myBSTree.InsertItem("C");
            myBSTree.InsertItem("E");
            myBSTree.InsertItem("G");
            myBSTree.InsertItem("I");
            myBSTree.InsertItem("H");

            //traverse tests
            buffer = "";
            myBSTree.InOrder(ref buffer); ;
            Console.WriteLine("in-order visit of BSTree " + buffer);

            buffer = "";
            myBSTree.PreOrder(ref buffer);
            Console.WriteLine("pre-order visit of BSTree " + buffer);

            buffer = "";
            myBSTree.PostOrder(ref buffer);
            Console.WriteLine("post-order visit of BSTree " + buffer);

            
            Console.WriteLine("BSTree height = " + myBSTree.Height().ToString());
            Console.WriteLine("BSTree count = " + myBSTree.Count().ToString());
            Console.WriteLine("BSTree contains C: " + myBSTree.Contains("C").ToString());
            Console.WriteLine("BSTree contains Z: " + myBSTree.Contains("Z").ToString());

            buffer = "";
            avlTree.InOrder(ref buffer);
            Console.WriteLine("in-order visit of AVLTree " + buffer);

            buffer = "";
            avlTree.PreOrder(ref buffer);
            Console.WriteLine("pre-order visit of AVLTree " + buffer);

            buffer = "";
            avlTree.PostOrder(ref buffer);
            Console.WriteLine("post-order visit of AVLTree " + buffer);


            AvlTree<int> myAvlTree = new AvlTree<int>();
            myAvlTree.InsertItem(1);
            myAvlTree.InsertItem(3);
            myAvlTree.InsertItem(2);
            buffer = "";
            myAvlTree.InOrder(ref buffer);
            Console.WriteLine("in-order visit of myAVLTree " + buffer);

            




            Console.ReadKey();
        }
    }
}
