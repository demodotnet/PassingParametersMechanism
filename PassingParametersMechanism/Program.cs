using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PassingParametersMechanism
{
    /*
     * Passing a value to a function is called as passing parameter mechanism.
     * 
     * what is parameter?
     * a variable which is declared with in method signature is called
     * as paramter.
     * 
     * why parameter?
     * whenever a method is required some value for its functionality
     * from outside we will go for paramters.
     * 
     * TYpes of parameters:
     * 1)Formal Parameters:
     * 2)Actual Parameters:
     * 
     * Formal Paramters:
     * called function parameters are called as formal parameters.
     * 
     * Actual Parameters:
     * calling function parameters are called as Actual parameters.
     * 
     */
    class myclass
    {
        internal void Add(int a, int b)//here add is called as called function
            //where as a and b are called as formal paramterers
        {
            int c = a + b;  
             Console.WriteLine("result is "+c);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj=new myclass();
            int x = 10;
            int y=20;
            obj.Add(x, y);//here add is called as calling function
            //where as x and y are called actual parameters.
        }
    }
}
