using System.Runtime.InteropServices;
using OpenTK.Mathematics;

namespace GKOpenRender.Primitives;

/// <summary>
/// Structs used to represent an object 
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct Vertex
{
    //the internal variable to 
    private const int VERT_DATA_SIZE = 9;
    
    //the cached vertex array created by the primitive 
    private float[] VertexData;
    
    //this is the position
    private readonly Vector3 VertexPosition; 
    private readonly GKColor VertexColor;
    private readonly Vector2i TextureCoordinates;

    /// <summary>
    /// Returns the value of the vertex data.
    /// </summary>
    /// <returns></returns>
    public float[] GetVertexData()
    {
        if(VertexData.Length == VERT_DATA_SIZE) return VertexData;
        
        //a vertex will store 9 pieces of data
        VertexData = new float[VERT_DATA_SIZE];
        
        //assign the array of the vertex data 
        VertexData[0] = VertexPosition.X;
        VertexData[1] = VertexPosition.Y;
        VertexData[2] = VertexPosition.Z;
        VertexData[3] = VertexColor.R;
        VertexData[4] = VertexColor.G;
        VertexData[5] = VertexColor.B;
        VertexData[6] = VertexColor.A;
        VertexData[7] = TextureCoordinates.X;
        VertexData[8] = TextureCoordinates.Y;
        
        //return the array
        return VertexData;
    }
    
    
}