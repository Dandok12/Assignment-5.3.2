//assignment 5.3.2 

//climb n steps of starcases 
//when you use inputs: n = 3 
//there are few ways to climb this stairs .. 
//1 + 1 + 1 or 2+1 or 1 + 2 and so on and on. 

//n-1 and n - 2, step n .

//finbonacchi.  F(k) = f(k-1) + F(k+2) , stairs = (stairs of n ) = stair (n -1) + s(n-2) 
//fibonacchi 1 1 2 3 5 8 ~~~
//staircases 1 3 5 8 ....
//eh same recurrence 
//using recursion? 
// but prob slower as value of n increases .


using System;

public class Stairs
{
    public int Climbstairs(int n)
    {
        if ( n == 0 ) return 0;
        if (n == 1) return 1;
        if (n == 2) return 2;

        return Climbstairs(n - 1) + Climbstairs(n - 2);
    }
}

class Assignment5_3_2
{
    static void Main()
    {
        Console.WriteLine("Enter number of steps: ");
        int n = int.Parse(Console.ReadLine());

        Stairs assignment = new Stairs();
        int result = assignment.Climbstairs(n);

        Console.WriteLine("Number of ways: " +result);
    }
}
