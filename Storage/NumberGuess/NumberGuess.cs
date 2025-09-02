// ask the user if they want to play
string? readResult;
while (true)
{
    Console.WriteLine("Do you want to play the number guessing game? (Y/N)");

    readResult = Console.ReadLine();
    if (readResult != null)
    {
        if (readResult.ToLower() == "y")
        {
            Console.WriteLine("Let's play!");

            // create a random number and present it to the user
            Random random = new Random();

            int winCounter = 0;
            int lostCounter = 0;

            Console.WriteLine("\nYou gotta choose a number between 1 and 10.\nIf you get 2 correct out of 5 tries, you get a prize. Ready? Here we go!");
            for (int i = 0; i < 5; i++)
            {
                int randomNumber = random.Next(1, 11);
                Console.WriteLine($"\n||Round number {i + 1}||\n");
                Console.WriteLine("Pick a number between 1 and 10!");
                string? userInput = Console.ReadLine();
                

                if (int.TryParse(userInput, out int userNumber))
                {
                    if (userNumber >= 1 && userNumber <= 10)
                        if (userNumber == randomNumber)
                        {
                            Console.WriteLine($"\nThe correct number was {randomNumber} and you guessed {userInput}. You got it right!");
                            winCounter++;
                        }
                        else
                        {
                            Console.WriteLine($"\nThe correct number was {randomNumber} and you guessed {userInput}. That's wrong!");
                            lostCounter++;
                        }

                    else
                    {
                        Console.WriteLine("That's not a valid number.");
                        i--; // retry the same round
                    }

                }
                else
                {
                    Console.WriteLine("That's not a valid number.");
                    i--; // retry the same round
                }


            }

            // Display scores to user
            Console.WriteLine($"\nLet's tally up the scores. Your final score was {winCounter} wins and {lostCounter} losses.");
            if (winCounter >= 2)
            {
                Console.WriteLine("That means you win! Your prize is a teddy bear. (imagine i gave you a teddy bear)\n");
            }

            else
            {
                Console.WriteLine("You lose!");
            }

            // send user back to start of loop and ask to play again
            continue;
        }
        else if (readResult.ToLower() == "n")
        {
            Console.WriteLine("\nAww. Maybe another time then.");
            break;
        }

        else
        {
            Console.WriteLine("\nHuh? What whas that? Speak up!");
        }
    }

}








