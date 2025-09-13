using System;

namespace MadSharp.Mad.MadNFMM.Hansen;

internal static class ImageIo
{
    public static IImage Read(File file)
    {
        return IBackend.Backend.LoadImage(file);
    }

    public static void GrabPixels(IImage image, int[] flexpix)
    {
        throw new NotImplementedException();
        /*

            PixelGrabber pixelgrabber = new PixelGrabber(image, 0, 0, 800, 450, flexpix, 0, 800);
            try {
                pixelgrabber.grabPixels();
            } catch (InterruptedException ignored) {

            }*/
    }

    public static IImage Read(byte[] file)
    {
        return IBackend.Backend.LoadImage(file);
    }
}