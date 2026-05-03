using Godot;
using System;

namespace GAC
{

    public class CharacterAudioBusManager
    {
        private static bool setup = false;

        private static string busPrefix = "GAC";

        public static void Setup(int highPriorityCount, int LowPriorityCount, string busPrefix = "GAC")
        {
            if (setup) throw new Exception("CharacterAudioBusManager setup has already been run");

            setup = true;

            CharacterAudioBusManager.busPrefix = busPrefix;

            int busCount = AudioServer.BusCount;

            for (int i = 0; i < highPriorityCount; i++)
            {
                AudioServer.AddBus(busCount + i);
            }

        }
        public static string GetBus(float lockTime, bool highPriority)
        {
            return "";
        }


    }


}
