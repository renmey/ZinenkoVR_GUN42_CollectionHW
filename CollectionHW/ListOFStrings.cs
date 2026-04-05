using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionHW
{
    public class ListOFStrings
    {

        public void TaskLoop()
        {
            List<string> gamelist = new List<string>
        {
            "fallout","baldurs gate","nier"
        };


            while (true)
            {
                Console.WriteLine("Enter the name of the game or enter '-exit' to quet");

                string input = Console.ReadLine();

                if (input == "-exit")
                {
                    break;
                }

                Console.WriteLine("List:");
                Console.WriteLine();
                gamelist.Add(input);

                foreach (var game in gamelist)
                {
                    Console.WriteLine(game);
                }

                Console.WriteLine("Enter another name of the game to insert in the middle of list");
                string middle = Console.ReadLine();

                gamelist.Insert((gamelist.Count/2), middle);

                Console.WriteLine("Updated list");
                foreach (var game in gamelist)
                {
                    Console.WriteLine(game);
                }


            }

        }
    }
}
