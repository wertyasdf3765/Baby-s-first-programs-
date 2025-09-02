// This is my second ever program, a word scrambler game
Random random = new Random();
string[] words = { "airplane", "guitar", "soda", "summer", "romance" };
List<string> wordList = new List<string>(words);
string scrambledWord = "";
string correctWord = "";

// This is the game
while (true)
{
    if (!askToPlay())
    {
        Console.WriteLine("Aww. Maybe another time.");
        break;
    }

    playGame();
}

// A method that takes a word from the list and scrambles it

string wordScrambler()
{
    string scrambledWord = "";
    int indexofWord = random.Next(wordList.Count); // Get a random index
    string word = wordList[indexofWord];           // Get the word at that index
    correctWord = word; // this will be used in the gameplay loop

    List<char> letters = new List<char>(word.ToCharArray()); // break the word down into letters

    while (letters.Count > 0) // ends when word has no more letters
    {
        int indexofLetter = random.Next(letters.Count); // get a random index
        string letter = letters[indexofLetter].ToString(); // get a letter at that index
        scrambledWord += letter; // add the letter to empty string
        letters.RemoveAt(indexofLetter); // remove the letter from the list of letters so it can't be chosen again
    }

    wordList.RemoveAt(indexofWord); // remove the word from the word list so it can't be chosen again

    return scrambledWord;
}

// A method that asks the user if they want to play
bool askToPlay()
{
    Console.WriteLine("\nDo you want to play the word scrambler game? (Y/N)");
    string? input = Console.ReadLine();

    return input?.Trim().ToLower() == "y";
}

// A method that goes through the main gameplay loop
void playGame()
{
    int roundNumber = 1;
    const int maxRounds = 5;
    int winCounter = 0;
    Console.WriteLine("\nYay! I'll show you a scrambled word. You have to guess it. There's 5 total. Let's go!");

    for (int i = 0; i < maxRounds; i++)
    {
        Console.WriteLine($"\n|Round number: {roundNumber}|");
        scrambledWord = wordScrambler();
        Console.WriteLine($"\nWhat is this word?: {scrambledWord}");
        string? answer = Console.ReadLine();

        if (answer?.ToLower().Trim() == correctWord)
        {
            Console.WriteLine("\nThat's correct!");
            winCounter++;
        }

        else
        {
            Console.WriteLine("\nWrong! Next word!");
        }

        roundNumber++;
    }


    Console.WriteLine("Thanks for playing!");
    Console.WriteLine($"Your final score was {winCounter}/{maxRounds}");

    return;
   

    
}





