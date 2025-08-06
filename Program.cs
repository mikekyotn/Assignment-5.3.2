namespace Assignment_5._3._2
{
    //Determine how many distinct ways to get to the top of n stairs.
    //Able to climb 1 or 2 steps at a time.
    //Status: Complete
    internal class Program
    {        
        static void Main(string[] args)
        {
            PrintOutput(1);
            PrintOutput(3);
            PrintOutput(5);
            PrintOutput(8);
            
            Console.ReadKey();
        }

        //stairs(1) = 1step = 1
        //stairs(2) = 1stepx2 + 2steps = 2 = (st1+1)+2step
        //stairs(3) = (st1+1+1)+(st1+2) +(st2+1) = 3 = (get to st2+1step) + (st1+2step) = 2+1
        //stairs(4) = (get to stairs3 in 3 ways + 1step)+ (get to stairs2 + 2step) = 3+2 = 5
        //stairs(5) = (get to stairs4 in 5 ways + 1 step)+(get to stairs3 + 2step) = 5+3 = 8
        //since can make only 1 or 2 steps at a time; need to know step(n-1) and step(n-2)
        // add them together to get ways to step n.
        static int CountWaysUpStairs(int totalStairs)
        {
            if (totalStairs <= 2)
            {
                return totalStairs;
            }
            else
            {
                int[] numWaysUp = new int[totalStairs + 1];
                numWaysUp[0] = 0;
                numWaysUp[1] = 1;
                numWaysUp[2] = 2;

                if (totalStairs > 2)
                {
                    for (int i = 3; i <= totalStairs; i++)
                    {
                        numWaysUp[i] = numWaysUp[i - 1] + numWaysUp[i - 2];
                    }
                }
                return numWaysUp[totalStairs];
            }           
        }
        static void PrintOutput(int n)
        {
            Console.Write($"Taking 1 or 2 steps at a time, ");
            Console.WriteLine($"there are {CountWaysUpStairs(n)} ways to get up {n} stairs.");
            Console.WriteLine();
        }
    }
}
