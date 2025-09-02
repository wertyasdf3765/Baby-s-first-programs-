/*This version that was improved with AI gets rid of magic numbers and implements methods that help simplify the game logic.
Unfortunately, it also removes the unique dialogue I wrote. I learned a lot about how to use methods through this improved version
and I hope I'll be able to use this knowledge in my next project.
*/
const int MinNumber = 1;
const int MaxNumber = 10;
const int MaxRounds = 5;
const int WinThreshold = 2;

Random random = new Random();

while (true)
{
    if (!AskToPlay()) break;
    PlayGame();
}

bool AskToPlay()
{
    Console.WriteLine("Do you want to play the number guessing game? (Y/N)");
    string? input = Console.ReadLine();
    return input?.ToLower() == "y";
}

void PlayGame()
{
    int wins = 0, losses = 0;
    Console.WriteLine($"\nPick a number between {MinNumber} and {MaxNumber}. " +
                      $"Get {WinThreshold} right out of {MaxRounds} tries to win!");

    for (int i = 0; i < MaxRounds; i++)
    {
        int guess = GetUserGuess(i + 1);
        int answer = random.Next(MinNumber, MaxNumber + 1);

        if (guess == answer)
        {
            Console.WriteLine($"Correct! It was {answer}.");
            wins++;
        }
        else
        {
            Console.WriteLine($"Wrong! It was {answer}.");
            losses++;
        }
    }

    Console.WriteLine($"\nScore: {wins} wins, {losses} losses.");
    Console.WriteLine(wins >= WinThreshold ? "You win a teddy bear!" : "Better luck next time!");
}

int GetUserGuess(int round)
{
    while (true)
    {
        Console.WriteLine($"\nRound {round} - Enter a number between {MinNumber} and {MaxNumber}:");
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int num) && num >= MinNumber && num <= MaxNumber)
            return num;

        Console.WriteLine("Invalid number. Try again.");
    }
}
