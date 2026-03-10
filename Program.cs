using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("==============================");
        Console.WriteLine("    ROCK PAPER SCISSORS       ");
        Console.WriteLine("==============================");

        // STEP 1: Get player name with validation
        string playerName = "";
        bool nameIsValid = false;

        while (!nameIsValid)
        {
            Console.Write("\nEnter your name: ");
            playerName = Console.ReadLine();

            if (string.IsNullOrEmpty(playerName))
                Console.WriteLine("Error: Name cannot be empty.");
            else if (playerName.Any(char.IsDigit))
                Console.WriteLine("Error: Name cannot contain numbers.");
            else if (playerName.Length < 3)
                Console.WriteLine("Error: Name must be at least 3 characters.");
            else if (!playerName.Any(c => "aeiouAEIOU".Contains(c)))
                Console.WriteLine("Error: Please enter a valid name.");
            else
                nameIsValid = true;
        }

        // STEP 2: Create the game object
        RockPaperScissors game = new RockPaperScissors(playerName, 3);

        // STEP 3: Play 3 rounds
        while (!game.IsGameOver())
        {
            Console.WriteLine($"\nRound {game.CurrentRound} of {game.TotalRounds}");
            Console.WriteLine("1. Rock");
            Console.WriteLine("2. Paper");
            Console.WriteLine("3. Scissors");

            // STEP 4: Get player choice with validation
            int choice = 0;
            while (choice < 1 || choice > 3)
            {
                Console.Write("Your choice (1-3): ");
                string input = Console.ReadLine();
                bool isNumber = int.TryParse(input, out choice);

                if (!isNumber || choice < 1 || choice > 3)
                {
                    Console.WriteLine("Error: Please enter 1, 2 or 3.");
                    choice = 0;
                }
            }

            // STEP 5: Convert number to choice
            string playerChoice = choice == 1 ? "Rock" : choice == 2 ? "Paper" : "Scissors";

            // STEP 6: Get computer choice and decide winner
            string computerChoice = game.GetComputerChoice();
            string result = game.DecideWinner(playerChoice, computerChoice);

            // STEP 7: Print round result
            game.PrintRoundResult(playerChoice, computerChoice, result);

            // STEP 8: Move to next round
            game.NextRound();
        }

        // STEP 9: Print final result
        game.PrintFinalResult();

        Console.ReadLine();
    }
}
