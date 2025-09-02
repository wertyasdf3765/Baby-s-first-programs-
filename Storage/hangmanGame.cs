// This my third ever program: a word guesser minigame

// How the game would work: The program randomly chooses a word from a word bank. The program displays to the user how many letters the word has. 
// The user has 5 guesses; either letters or words.

// Where to pickup where I left off: we have all the methods , now just put the game together
Random random = new Random();

string[] tempWordBank = { "disc", "lemon", "blacksmith", "wine", "tangerine" };
List<string> wordBank = new List<string>(tempWordBank);
string word = "";
string blankWord = "";
List<char> letters;
string? userGuess = "";

while (true)
{
    if (!askToPlay())
    {
        Console.WriteLine("Aww. Maybe another time.");
        break;
    }

    gameplayCode();
}

bool askToPlay()
{
    Console.WriteLine("Do you want to play the hangman game? (Y/N)");

    string? userInput = Console.ReadLine();

    return userInput?.Trim().ToLower() == "y";
}

// a method that chooses a word randomly and presents it to the user
string wordChooser()
{
    int indexOfWord = random.Next(wordBank.Count());
    string word = wordBank[indexOfWord];

    // take the word, count the letters, tell it to the user, and display underscores
    int wordLength = word.Length;

    letters = word.ToList();
    blankWord = new string('_', wordLength);

    Console.WriteLine($"This word has {wordLength} letters.\n{blankWord}");


    return word;

}

// a method that presents that takes user guesses and updates the word
void gameplayCode()
{
    int maxGuesses = 5;
    int roundNumber = 1;

    Console.WriteLine($"\nYou have {maxGuesses} guesses.");
    Console.WriteLine($"Round number {roundNumber}!");
    word = wordChooser();
    Console.WriteLine("Guess the word. Enter a letter or solve it entiretly.");

    for (int i = 0; i < maxGuesses; i++)
    {
        Console.WriteLine($"\nRound number {roundNumber}!\n{blankWord}");
        userGuess = Console.ReadLine()?.Trim().ToLower();

        if (userGuess == word)
        {
            Console.WriteLine("That's correct you got the word");
            Console.WriteLine($"The correct word was {word}");
            break;
        }

        if (userGuess?.Length < 1 && userGuess != word)
        {
            Console.WriteLine("Please enter a valid input.");
            roundNumber--;
        }

        letterChecker();

        if (roundNumber == maxGuesses)
        {
            Console.WriteLine("You have run out of guesses.");
            break;
        }

        roundNumber++;
    }

    Console.Write("Thanks for playing!\n");
    return;
}

void letterChecker()
{
    if (!string.IsNullOrEmpty(userGuess) && word.Contains(userGuess))
    {
        Console.WriteLine("Yes!");

        for (int i = 0; i < letters.Count; i++)
        {
            if (letters[i] == userGuess[0]) // creates char of userGuess
            {
                char[] blankArray = blankWord.ToCharArray();
                blankArray[i] = letters[i];
                blankWord = new string(blankArray);
            }
        }
    }


    else
    {
        Console.WriteLine("That guess is incorrect.");
    }

    return;
}