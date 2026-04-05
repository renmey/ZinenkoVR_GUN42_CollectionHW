namespace CollectionHW
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("Enter 1,2 or 3 to choose task");

            int task = int.Parse(Console.ReadLine()); 
            switch (task)
            {
                case 1:
                    new ListOFStrings().TaskLoop();
                    break;


                case 2:
                    new StudentsDictionary().TaskLoop();
                    break;


                case 3:
                    new CreateList().TaskLoop();
                    break;

                    default:
                    Console.WriteLine("Invalid input!");
                    break;


            }


                


        }

       


    }
}
