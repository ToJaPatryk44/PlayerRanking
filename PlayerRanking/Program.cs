using System;
using System.Collections.Generic;
using System.Linq;
	
namespace PlayerRanking
{
	class Player
	{
		public string Name { get; set; }
		public int Score { get; set; }
	}
	
	class Program
	{
		static void Main()
		{
			List<Player> players = new List<Player>();

			while (true)
			{

				Console.WriteLine("Welcome to my game!");
				Console.WriteLine("1. Add a player");
				Console.WriteLine("2. Select a ranking");
				Console.WriteLine("3. Exit");

				Console.WriteLine("Select a ranking option: ");
				string choice = Console.ReadLine();

				if (choice == "1")
				{
					Console.WriteLine("Podaj imię gracza: ");
					string name = Console.ReadLine();

					Console.WriteLine("Podaj wynik gracza: ");
					int score = int.Parse(Console.ReadLine());


					players.Add(new Player { Name = name, Score = score });
					Console.WriteLine("Gracz dodany!");
				}
				else if (choice == "2")
				{
					var ranking = players.OrderByDescending(p => p.Score);
					foreach (var Player in ranking)
					{
						Console.WriteLine($"{Player.Name}, {Player.Score} pkt");
					}			
				}
				else if (choice == "3")

				{
					break;
				}
			}
		}
	}
}