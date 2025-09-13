using System;
using MadSharp.Mad.MadNFMM.Hansen;

namespace MadSharp.Mad;

public interface IBackend
{
    public static IBackend Backend { get; set; }

    IRadicalMusic LoadMusic(File file);
    IImage LoadImage(File file);
    IImage LoadImage(ReadOnlySpan<byte> file);
    void StopAllSounds();
    ISoundClip GetSound(string filePath);
    IGraphics Graphics { get; }
    void SetAllVolumes(float vol);
}