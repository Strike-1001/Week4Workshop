namespace Week4Workshop
{
    public class Player
    {
        public string playerName;
        public int level;
        public int health;

        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        public Player(string name, int lvl, int hp)
        {
            playerName = name;
            level = lvl;
            health = hp;
        }
    }

    public static class Task4
    {
        public static void Run()
        {
            Player p1 = new Player();

            Player p2 = new Player("Warrior", 10, 100);

            Console.WriteLine($"Player: {p2.playerName}, Level: {p2.level}, Health: {p2.health}");
        }
    }
}
