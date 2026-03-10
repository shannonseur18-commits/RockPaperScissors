using System;

public class RockPaperScissors
{
    // PROPERTIES
    public string PlayerName { get; private set; }
    public int PlayerWins { get; private set; }
    public int ComputerWins { get; private set; }
    public int CurrentRound { get; private set; }
    public int TotalRounds { get; private set; }

    // CONSTRUCTOR - validation at the door
    public RockPaperScissors(string playerName, int totalRounds)
    {
        // Validate player name
        if (string.IsNullOrEmpty(playerName))
            throw new ArgumentException("Player name cannot be empty.");

        if (playerName.Any(char.IsDigit))
            throw new ArgumentException("Player name cannot contain numbers.");

        if (playerName.Length < 3)
            throw new ArgumentException("Player name must be at least 3 characters.");

        if (!playerName.Any(c => "aeiouAEIOU".Contains(c)))
            throw new ArgumentException("Please enter a valid name.");

        // Validate rounds
        if (totalRounds <= 0)
            throw new ArgumentException("Total rounds must be greater than zero.");

        PlayerName = playerName;
        TotalRounds = totalRounds;
        PlayerWins = 0;
        ComputerWins = 0;
        CurrentRound = 1;
    }

    // METHOD - computer picks randomly
    public string GetComputerChoice()
    {
        string[] choices = { "Rock", "Paper", "Scissors" };
        Random random = new Random();
        return choices[random.Next(0, 3)];
    }

    // METHOD - decide who wins the round
    public string DecideWinner(string playerChoice, string computerChoice)
    {
        // DRAW - same choice
        if (playerChoice == computerChoice)
            return "Draw";

        // PLAYER WINS
        if ((playerChoice == "Rock" && computerChoice == "Scissors") ||
            (playerChoice == "Scissors" && computerChoice == "Paper") ||
            (playerChoice == "Paper" && computerChoice == "Rock"))
        {
            PlayerWins++;
            return "Player";
        }

        // COMPUTER WINS
        ComputerWins++;
        return "Computer";
    }

    // METHOD - move to next round
    public void NextRound()
    {
        if (CurrentRound < TotalRounds)
            CurrentRound++;
    }

    // METHOD - check if game is over
    public bool IsGameOver()
    {
        return CurrentRound >= TotalRounds;
    }

    // METHOD - get the overall winner after all rounds
    public string GetOverallWinner()
    {
        if (PlayerWins > ComputerWins) return "Player";
        if (ComputerWins > PlayerWins) return "Computer";
        return "Draw";
    }

    // METHOD - print round result
    public void PrintRoundResult(string playerChoice, string computerChoice, string result)
    {
        Console.WriteLine($"\nRound {CurrentRound}:");
        Console.WriteLine($"{PlayerName} chose:  {playerChoice}");
        Console.WriteLine($"Computer chose:     {computerChoice}");

        if (result == "Draw")
            Console.WriteLine("Result: It is a Draw!");
        else if (result == "Player")
            Console.WriteLine($"Result: {PlayerName} wins this round!");
        else
            Console.WriteLine("Result: Computer wins this round!");

        Console.WriteLine($"Score — {PlayerName}: {PlayerWins} | Computer: {ComputerWins}");
    }

    // METHOD - print final result
    public void PrintFinalResult()
    {
        Console.WriteLine("\n==============================");
        Console.WriteLine("         GAME OVER            ");
        Console.WriteLine("==============================");
        Console.WriteLine($"{PlayerName}: {PlayerWins} wins");
        Console.WriteLine($"Computer:    {ComputerWins} wins");

        string winner = GetOverallWinner();
        if (winner == "Player")
            Console.WriteLine($"\n🏆 {PlayerName} wins the game!");
        else if (winner == "Computer")
            Console.WriteLine("\n🤖 Computer wins the game!");
        else
            Console.WriteLine("\n🤝 It is a Tie!");
    }
}
