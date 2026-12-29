using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeyboardMotion
{
    public enum Directions { 
        up,
        down,
        left,
        right
    };
    class Setting
    {
        public static  int Height { get; set; }
        public static int Weight { get; set; }
        public static int Speed  { get; set; }
        public static int Score  { get; set; }
        public static int Points { get; set; }
        public static bool GameOver { get; set; }
        public static Directions direction { get; set; }

        public Setting() { 
        Height = 16;
        Weight = 16;
        Speed  = 16;
        Score  =  0;
        Points =100;
        GameOver = false;
        direction = Directions.down;

        }


    
    }
}
