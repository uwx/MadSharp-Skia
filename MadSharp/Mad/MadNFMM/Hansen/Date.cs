using System;

namespace MadSharp.Mad.MadNFMM.Hansen;

public class Date
{
    public long Time { get; } = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
}