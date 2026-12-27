using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perfect_maze
{
    public class TGameSettings
    {
        public static TGameSoundtrack Soundtrack { get; } = new TGameSoundtrack();
        public static bool IsMuted { get; set; } = false;
        public static float SavedVolume { get; set; } = 0.5f;
    }
}
