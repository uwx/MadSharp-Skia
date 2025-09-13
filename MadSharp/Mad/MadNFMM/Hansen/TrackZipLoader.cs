namespace MadSharp.Mad.MadNFMM.Hansen;

internal class TrackZipLoader
{
    public static IRadicalMusic LoadLegacy(int i, string astring, int i52)
    {
//            throw new NotImplementedException();
        return IBackend.Backend.LoadMusic(new File("music/stage" + i + ".zip"));
    }
}