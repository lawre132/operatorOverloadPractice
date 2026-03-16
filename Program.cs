namespace operatorOverloadPractice
{
    public class Character
    {
        public string name;
        public int hp; // Health value
        public int pwr; // Damage/Healing value
        public int def; // Defence value
        public Character(string name, int hp, int pwr)
        {
            this.name = name;
            this.hp = hp;
            this.pwr = pwr;
        }
        // Operator overload
        public static Character operator ++(Character self)
            {
                self.hp++;
                return self;
            }
        public static Character operator --(Character self)
        {
            self.hp--;
            return self;
        }
        public static Character operator +(Character self, Character other)
        {
            self.hp+= other.pwr;
            return self;
        }
        public static Character operator -(Character self, Character other)
        {
            self.hp -= other.pwr;
            return self;
        }
        public static bool operator >(Character self, Character other)
        {
            if (self.hp > other.hp)
                return true;
            else
                return false;
        }
        public static bool operator <(Character self, Character other)
        {
            if (self.hp < other.hp)
                return true;
            else
                return false;
        }
        // Methods
        public void display()
        {
            Console.WriteLine($"{name} HP:{hp}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Character player1 = new Character("p1", 10, 3);
            Character player2 = new Character("p2", 5, 5);

            Console.WriteLine("Test: > and < operator");
            player1.display();
            player2.display();
            if (player1 > player2) Console.WriteLine($"Player 1 has more health then player 2");
            if (player1 < player2) Console.WriteLine($"Player 1 has less health then player 2");
            if (player2 > player1) Console.WriteLine($"Player 2 has more health then player 1");
            if (player2 < player1) Console.WriteLine($"Player 2 has less health then player 1");

            Console.WriteLine("\nTest: - operator");
            player1 -= player2;
            player2 -= player1;
            player1.display();
            player2.display();

            Console.WriteLine("\nTest: + operator");
            player1 += player2;
            player2 += player1;
            player1.display();
            player2.display();

            Console.WriteLine("\nTest: ++ operator");
            player1++;
            player2++;
            player1.display();
            player2.display();

            Console.WriteLine("\nTest: -- operator");
            player1--;
            player2--;
            player1.display();
            player2.display();
        }
    }
}
