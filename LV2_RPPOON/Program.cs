namespace LV2_RPPOON
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Testiranje FlexibleDiceRoller ---");
            FlexibleDiceRoller flexRoller = new FlexibleDiceRoller();

            flexRoller.InsertDie(new Die(6));
            flexRoller.InsertDie(new Die(10));
            flexRoller.InsertDie(new Die(6));

            flexRoller.SetLogger(new ConsoleLogger());
            //flexRoller.SetLogger(new FileLogger("rolling_results.txt"));

            flexRoller.RollAllDice();
            flexRoller.LogRollingResults();

            Console.WriteLine("Uklanjam kockice sa 6 stranica...");
            flexRoller.RemoveDiceBySides(6);

            flexRoller.RollAllDice();
            flexRoller.LogRollingResults();


            Console.WriteLine("\n--- Testiranje ClosedDiceRoller ---");
            ClosedDiceRoller closedRoller = new ClosedDiceRoller(5, 8);

            closedRoller.RollAllDice();

            Console.WriteLine("Bacanje zatvorenog stroja gotovo!");
        }
    }
}
