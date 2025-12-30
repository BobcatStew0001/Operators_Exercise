namespace  OperatorsExercise
{
	class Program
	{
		public static double AreaOfCircle(double r)
		{
		return Math.PI * Math.Pow(r, 2);
		}
		static void Main(string[] args)
		{
			int a = 17;
			int b = 4; 
			
			int sum = a + b;
			Console.WriteLine(sum);
			int difference = a - b;
			Console.WriteLine(difference);
			int product = a * b;
			Console.WriteLine(product);
			
			int quotient = a / b;
			int remainder = a % b;
			
			
			Console.WriteLine($"{a}/{b} is {quotient} remainder {remainder}.");
			
			Console.WriteLine("Give me a radius?");
			double radius = double.Parse(Console.ReadLine());
			Console.WriteLine(AreaOfCircle(radius));
		
			

		


		}
	}
}