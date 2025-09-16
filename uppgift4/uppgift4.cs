namespace uppgift4
{
    public class uppgift4
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            Console.WriteLine("Greetings traveler im thinking a number between 5. Pick a number");

            int AnsNum = random.Next(1, 5);

            int playerNum = Convert.ToInt16(Console.ReadLine());

            if (playerNum == AnsNum)
            {
                Console.WriteLine("You guessed right!");
            }
            else if (playerNum > AnsNum)
            {
                Console.WriteLine("You guessed to high");
            }
            else
            {
                Console.WriteLine("You gussed to low");
            }
        }
    }
}