class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to the Guess My Number game!");

        string playAgain = "yes";

        while (playAgain.ToLower() == "yes")
        {
            Random random = new Random();
            int magicNumber = random.Next(1, 101);
            int guess = 0;
            int attempts = 0;

            Console.WriteLine("I have picked a number between 1 and 100. Try to guess it!");

            while (guess != magicNumber)
            {
                Console.Write("Enter your guess: ");

                if (int.TryParse(Console.ReadLine(), out guess))
                {
                    attempts++;

                    if (guess < magicNumber)
                        Console.WriteLine("Higher");
                    else if (guess > magicNumber)
                        Console.WriteLine("Lower");
                    else
                        Console.WriteLine($"You guessed it in {attempts} {(attempts == 1 ? "guess" : "guesses")}!");
                }
                else
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }

            Console.Write("Do you want to play again? (yes/no): ");
            playAgain = Console.ReadLine();
            Console.WriteLine();
        }

        Console.WriteLine("Thanks for playing! Goodbye.");
    }
}
