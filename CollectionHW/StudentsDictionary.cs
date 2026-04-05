using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionHW
{
     public class StudentsDictionary
    {
        public void TaskLoop()
        {
            Dictionary<string, int> students = new Dictionary<string, int>();
            while (true)
            {
                Console.WriteLine("Enter student name or enter '-exit' to quet");
                string name = Console.ReadLine();

                if (name == "-exit")
                {
                    break;
                }

                Console.WriteLine("Enter a grade from 2 to 5");


                int grade;
                while (true)
                {
                    int tryInput = int.Parse(Console.ReadLine());
                    if (tryInput< 2 || tryInput > 5)

                    {
                        Console.WriteLine("Invalide grade, try again");
                        continue;
                    }
                    grade = tryInput;
                    break;

                }

                students[name] = grade;

                Console.WriteLine("Search name:");
                string searchName = Console.ReadLine();

                if (students.ContainsKey(searchName))
                {
                    Console.WriteLine($"Grade of {searchName}: {students[searchName]}");

                }
                else
                {
                    Console.WriteLine("Student not found.");
                }



            }
        }
    }
}
