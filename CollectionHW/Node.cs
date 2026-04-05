using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionHW
{
    public class Node
    {
        public int Value;
        public Node Next;
        public Node Prev;


        //необходим конструктор, чтоб принимать аргументы для нашего списка
        public Node(int Value) {
            this.Value = Value;
        }
       
    }
}
