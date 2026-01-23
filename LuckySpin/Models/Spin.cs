using System;
using System.Linq;

namespace LuckySpin.Models
{
    public class Spin
    {
        private Random random = new Random();
        private int[] numbers; // holds the spin numbers

        // Constructor
        public Spin()
        {
            numbers = new int[] { random.Next(10), random.Next(10), random.Next(10) };
        }

        // Read-only property
        public int[] Numbers
        {
            get { return numbers; }
        }

        // Spin Method
        public bool isWinning(Player player)
        {
            return (player == null || player.Luck == null)
                ? false
                : numbers.Contains(player.Luck.Value);
        }
    }
}
