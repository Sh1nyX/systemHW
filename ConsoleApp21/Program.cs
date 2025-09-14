using System.Diagnostics;

namespace ConsoleApp21
{
	internal class Program
	{
		static void Main(string[] args)
		{
			/*//Task 1
			Process process = new Process();

			process.StartInfo.FileName = "notepad.exe"; 
			process.Start();
			Console.WriteLine("Process startanul");

			process.WaitForExit();

			Console.WriteLine("Process stopanul");*/

			Process process = new Process();
			process.StartInfo.FileName = "notepad.exe";
			process.Start();

			Console.WriteLine("1. Wait for end\n2. Exit");
			int menu = int.Parse(Console.ReadLine());

			
			switch(menu)
			{
				case 1:
					Console.WriteLine("Waiting for end"); 
					process.WaitForExit();
					Console.WriteLine("Process zakinchivsya");
					break;
				case 2:
					process.CloseMainWindow();
					Console.WriteLine("Process zakinchivsya");
					break;
				default:
					Console.WriteLine("Wrong input");
					break;
			}

		}
	}
}
