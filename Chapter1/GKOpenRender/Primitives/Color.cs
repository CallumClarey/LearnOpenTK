using System;
using System.Runtime.InteropServices;

namespace GKOpenRender.Primitives;

[StructLayout(LayoutKind.Sequential)]
public struct GKColor
{
    /// <summary>
    /// The method of colour storage 
    /// </summary>
    public enum ColorStoreType{ Normalised, Standard}
    
    //backing variables of the colours 
    public float R { get;  private set; }
    public float G { get;  private set; }
    public float B { get;  private set; }
    public float A { get;  private set; }


    /// <summary>
    /// Constructor takes values between 0 and 1 for a colour
    /// </summary>
    /// <param name="red"></param>
    /// <param name="green"></param>
    /// <param name="blue"></param>
    /// <param name="alpha"></param>
    /// <param name="storeType"></param>
    public GKColor(float red, float green, float blue, float alpha, ColorStoreType storeType = ColorStoreType.Standard)
    {
        switch (storeType)
        {
            case ColorStoreType.Normalised:
                R = float.Clamp(red, 0.0f, 1.0f);
                G = float.Clamp(green, 0.0f, 1.0f);
                B = float.Clamp(blue, 0.0f, 1.0f);
                A = float.Clamp(alpha, 0.0f, 1.0f);
                break;
            case ColorStoreType.Standard:
                R = float.Clamp(red, 0.0f, 255f) / 255f;
                G = float.Clamp(green, 0.0f, 255f) / 255f;
                B = float.Clamp(blue, 0.0f, 255f) / 255f;
                A = float.Clamp(alpha, 0.0f, 255f) / 255f;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(storeType), storeType, null);
        }
    }

    
}