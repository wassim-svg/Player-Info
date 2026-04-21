using System;
using System.Diagnostics;
namespace Reflection
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Player> Player = new List<Player>();
            Player player1 = new Player
            {
                name = "John",
                age = 25,
                team = "Team A",
                powers = 90,
                shoot = 85,
                shooting = 80,
                dribbling = 95
            };

            Player player2 = new Player
            {
                name = "Mike",
                age = 30,
                team = "Team B",
                powers = 85,
                shoot = 80,
                shooting = 75,
                dribbling = 90
            };

            foreach(var player in Player)
            {
                var properties = player.GetType().GetProperties();
                foreach(var prop in properties)
                {
                    var skillAttribute = (skill)Attribute.GetCustomAttribute(prop, typeof(skill));
                    if(skillAttribute != null)
                    {
                        var value = prop.GetValue(player);
                        if(!skillAttribute.valid(value))
                        {
                            Console.WriteLine(new error(prop.Name, value.ToString()));
                        }
                    }
                }
            }
           

            Console.ReadKey();
        }
    }
    public class Player
    {
        public string name { get; set; }
        public int age { get; set; }
        public string team { get; set; }
        [skill(1, 100)]

        public int powers { get; set; }

        [skill(1, 100)]

        public int shoot { get; set; }
        [skill(1, 100)]

        public int shooting { get; set; }
        [skill(1, 100)]
        public int dribbling { get; set; }

        public override string ToString()
        {
            return $"Player: {name}, Age: {age}, Team: {team}, Powers: {powers}, Shoot: {shoot}, Shooting: {shooting}, Dribbling: {dribbling}";
        }
    }

    public class skill: Attribute
    {
        

        public string name { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public skill(int min, int max)
        {
            this.min = min;
            this.max = max;
        }

        public bool valid(object obj) {

            var value = (int)obj;
            return value >= min && value <= max;
        }
    }

    public class error
    {
        private string field;
        private string value;

        public error(string field, string value)
        {
            this.field = field;
            this.value = value;
        }

        public override string ToString()
        {
            return $"Error: {field} has invalid value {value}";
        }
    }
}
