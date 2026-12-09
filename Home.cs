using System;

namespace VsCodeProject
{
	internal static class Home
	{
		private static void Main()
		{
			Console.WriteLine("Git test sample");

			var message = CreateStatusMessage("working tree");
			Console.WriteLine(message);

			Console.WriteLine($"2 + 3 = {Add(2, 3)}");
		}

		private static string CreateStatusMessage(string status)
		{
			return $"Current Git status: {status}";
		}

		private static int Add(int left, int right)
		{
			return left + right;
		}
	}
}
