using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W3_learning
{
    class HelloWorld
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
			Console.WriteLine("I am Learning C#");
			Console.WriteLine(3 + 3);
			Console.Write("wauw"); //difference, this wont create a new line after.
			Console.Write("line");
			/* Multi line comment 
             In C#, there are different types of variables (defined with different keywords), for example:

			int - stores integers (whole numbers), without decimals, such as 123 or -123
			double - stores floating point numbers, with decimals, such as 19.99 or -19.99
			char - stores single characters, such as 'a' or 'B'. Char values are surrounded by single quotes
			string - stores text, such as "Hello World". String values are surrounded by double quotes
			bool - stores values with two states: true or false */

			string name = "Mikki";
			Console.WriteLine(name);
			int myNum = 37;
			Console.WriteLine(myNum);
			int myNum2; //You can also declare a variable without assigning the value, and assign the value later:
			myNum2 = 25;
			Console.WriteLine(myNum2);

			int myNum1 = 204;
			myNum1 = 1001; // myNum is now 1001
			Console.WriteLine(myNum1);

			const int kun500 = 500; //This value will ALWAYS be 500, and cannot be rewritten.
									//kun500 = 10; //error
			Console.WriteLine(kun500);

			Console.WriteLine("test af ny opdatering til git");
		}

	}
}
