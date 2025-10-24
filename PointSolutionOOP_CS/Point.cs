using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point
{
	class Point
	{
		double x;
		double y;
		public double X
		{
			get { return x; }
			set { x = value; }
		}
		public double Y
		{
			get { return y; }
			set { y = value; }
		}
		//public double GetX()
		//{
		//	return x;
		//}
		//public double GetY()
		//{
		//	return y;
		//}
		//public void SetX(double x)
		//{
		//	this.x = x;
		//}
		//public void SetY(double y)
		//{
		//	this.y = y;
		//}
		/*Auto*/
		//public double X { get; set; }
		//public double Y { get; set; }

		public Point(double x = 0, double y = 0)
		{
			X = x; Y = y;
			Console.WriteLine($"Constructor:\t{this.GetHashCode()}");
		}
		public Point(Point other)
		{
			this.X = other.X; this.Y = other.Y;
			Console.WriteLine($"CopeConstructor:\t{this.GetHashCode()}");
		}
		~Point()
		{
			Console.WriteLine($"Destructor:\t{this.GetHashCode()}");
		}

		public static Point operator +(Point a, Point b)
		{
			return new Point(a.X + b.X,	a.Y + b.Y);
		}
		public void Info()
		{
			Console.WriteLine($"X = {X}, Y = {Y}");
		}
	}
}
