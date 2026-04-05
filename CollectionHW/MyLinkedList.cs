using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionHW
{
    public class MyLinkedList
    {
        private Node Head;
        private Node Tail;

        
        public void Add(int value)
        {
            Node node = new Node(value);


            //если список пустой
            if (Head == null)
            {
                Head = Tail = node;
                return;
            }


            Node currentNode = Head;

            while (currentNode.Next != null)
            {
                currentNode = currentNode.Next;
            }
            currentNode.Next = node;
            node.Prev = currentNode;

            Tail = node;
        }

        //вывод списка в прямрм порядке
        public void Forward()
        {
            Node currentNode = Head;
            while (currentNode != null)
            {
                Console.Write(currentNode.Value + ", ");
                currentNode = currentNode.Next;
            }
            Console.WriteLine();

        }
        //в обратном порядке
        public void BackWard()
        {
            Node currentNode = Tail;
            while (currentNode != null)
            {
                Console.Write(currentNode.Value + ", ");
                currentNode = currentNode.Prev;
            }
            Console.WriteLine();

        }



    }
}
