namespace Khanov_ISP_231_Lab7_Samost
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1.
            Book book1 = new Book();
            book1.PrintInfo();

            Book book2 = new Book("Война и мир", "Толстой", 1869, true);
            book2.PrintInfo();

            Console.WriteLine();

            //Задание 2.
            BankAccount account = new BankAccount();
            account.Deposit(1000);
            account.Withdraw(500);
            account.PrintBalance();

            Console.WriteLine();

            //Задание 3.
            Car car = new Car("Lifan Solano", 150);
            car.Accelerate(120);
            car.Brake();

            Console.WriteLine();

            //Задание 4.
            Dice dice6 = new Dice(6);
            Console.Write("6-гранный кубик: ");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(dice6.Roll());
                if (i < 2)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();

            Dice dice12 = new Dice(12);
            Console.Write("12-гранный кубик: ");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(dice12.Roll());
                if (i < 2)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();

            Console.WriteLine();

            //Задание 5.
            Character voin = new Character(200, 100);
            Console.WriteLine($"Воин: Здоровья - {voin.Health}, Маны - {voin.Mana}");
            voin.Attack();
            Console.WriteLine();
            Character mag = new Character(100, 400);
            Console.WriteLine($"Маг: Здоровья - {mag.Health}, Маны - {mag.Mana}");
            mag.Attack();
            Console.WriteLine();
            Character luchnic = new Character(130, 200);
            Console.WriteLine($"Лучник: Здоровья - {luchnic.Health}, Маны - {luchnic.Mana}");
            luchnic.Attack();

        }
    }
}
