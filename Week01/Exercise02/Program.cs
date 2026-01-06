class Program
{
    static void Main()
    {

        Console.Write("Enter your numeric grade (0-100): ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int grade))
        {
            string letter = "";
            string sign = "";

            if (grade >= 90)
                letter = "A";
            else if (grade >= 80)
                letter = "B";
            else if (grade >= 70)
                letter = "C";
            else if (grade >= 60)
                letter = "D";
            else
                letter = "F";

            if (letter != "A" && letter != "F")
            {
                if (grade % 10 >= 7)
                    sign = "+";
                else if (grade % 10 < 3)
                    sign = "-";
            }

            if (letter == "A" && grade < 100)
                sign = "-";

            if (grade >= 70)
                Console.WriteLine($"Congratulations! You passed the course with a {letter}{sign}.");
            else
                Console.WriteLine($"You got {(letter == "F" ? "an" : "a")} {letter}{sign}. Keep trying, you can do better next time!");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number.");
        }
    }
}
