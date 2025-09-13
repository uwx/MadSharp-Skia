using MadSharp.Mad.MadNFMM.Util;

namespace MadSharp.Mad.MadNFMM.Hansen;

public class HansenRandom
{
    public static double Double()
    {
        return System.Random.Shared.NextDouble();
    }

    public static bool Boolean()
    {
        return System.Random.Shared.Next(0, 2) == 0;
    }
}