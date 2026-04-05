using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionHW
{
    public class CreateList
    {

        public void TaskLoop()
        { 
        MyLinkedList linkedList = new MyLinkedList();

            Console.WriteLine("Enter number of elements from 3 to 6:");
            int number;

            while (true)
            {
                int tryInput = int.Parse(Console.ReadLine());
                if (tryInput < 3 || tryInput > 6)

                {
                    Console.WriteLine("Invalide grade, try again");
                    continue;
                }
                number = tryInput;
                break;
            }

            for (int i = 0; i < number; i++)
            {
                Console.WriteLine($"Enter value {i + 1}:");
                int value = int.Parse(Console.ReadLine());
                linkedList.Add(value);
            }

            Console.WriteLine("List forward:");
            linkedList.Forward();

            Console.WriteLine();

            Console.WriteLine("List backward:");
            linkedList.BackWard();


        }

     }
}
