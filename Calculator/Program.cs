using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Enter expression: ");
			string expression = Console.ReadLine();
			expression = expression.Replace(".", ",");
			expression = expression.Replace(" ", "");
			Console.WriteLine(expression);

			char[] operations = new char[] { '+', '-', '*', '/' };
			string[] operands = expression.Split(operations);
			double[] values = new double[operands.Length];
			for (int i = 0; i < operands.Length; i++)
			{
				values[i] = Convert.ToDouble(operands[i]);
				Console.Write($"{values[i]}\t");
			}
			Console.WriteLine();

			char[] digits = "0123456789.".ToCharArray();
			/*for (int i = 0; i < digits.Length; i++)
			{
				Console.Write($"{digits[i]}\t");
			}
			Console.WriteLine();*/

			string[] operators = expression.Split(digits);
			for (int i = 0; i < operators.Length; i++)
			{
				Console.Write($"{operators[1]}\t");
			}
			Console.WriteLine();

			//if(expression.Contains("+"))
			//	Console.WriteLine($"{values[0]} + {values[1]} = {values[0] + values[1]}");
			//else if(expression.Contains("-"))
			//	Console.WriteLine($"{values[0]} - {values[1]} = {values[0] - values[1]}");
			//else if(expression.Contains("*"))
			//	Console.WriteLine($"{values[0]} * {values[1]} = {values[0] * values[1]}");
			//else if(expression.Contains("/"))
			//	Console.WriteLine($"{values[0]} / {values[1]} = {values[0] / values[1]}");

			/*switch (expression[expression.IndexOfAny(operations)])
			{
				case '+': Console.WriteLine($"{values[0]} + {values[1]} = {values[0] + values[1]}"); break;
				case '-': Console.WriteLine($"{values[0]} - {values[1]} = {values[0] - values[1]}"); break;
				case '*': Console.WriteLine($"{values[0]} * {values[1]} = {values[0] * values[1]}"); break;
				case '/': Console.WriteLine($"{values[0]} / {values[1]} = {values[0] / values[1]}"); break;
			}*/


		}
	}
}
