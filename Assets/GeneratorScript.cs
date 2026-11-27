using Unity.Mathematics;
using UnityEngine;
using System;

public class GeneratorScript : MonoBehaviour
{
    public int LakeSize = 100;
    public float LakeDepth = -100f;
    public int Seed = 0;
    public int GridSize = 5;
    public int ObstacleCount = 100;
    float GetLakeFloorHeight(int X, int Z)
    {
        if (X == -LakeSize / 2 || X == LakeSize / 2 || Z == -LakeSize / 2 || Z == LakeSize / 2)
        {
            return 0;
        }
        if (X <= 20 && X >= -20 && Z <= 20 && Z >= -20)
        {
            return LakeDepth;
        }
        else
        {
            float NoiseX = X + Seed;
            float NoiseZ = Z + Seed;
            float Noise = Mathf.PerlinNoise(NoiseX * 0.05f, NoiseZ * 0.05f);
            float NoiseMultiplier = Mathf.Lerp(0.95f, 1.05f, Noise);
            float ShapeNoise = Mathf.PerlinNoise(NoiseX * 0.02f, NoiseZ * 0.02f);
            float ShapeOffset = Mathf.Lerp(-10f, 10f, ShapeNoise) * Mathf.InverseLerp(0, LakeSize / 2 - 20, Mathf.Max(Mathf.Abs(X), Mathf.Abs(Z)) - 20);
            float FloorNoise = Mathf.Lerp(-1f, 1f, Mathf.PerlinNoise(NoiseX * 0.1f, NoiseZ * 0.1f));
            float Y;
            Y = Mathf.SmoothStep(
                LakeDepth,
                0,
                (Mathf.Sqrt(GetDistance(Z) * GetDistance(Z) + GetDistance(X) * GetDistance(X)) + ShapeOffset)
                / (LakeSize / 2 - 20)
                * NoiseMultiplier
            );
            return Y + FloorNoise;
            
        }
    }

    int GetDistance(int Pos)
    {
        if (Pos > 20)
        {
            return math.abs(Pos - 20);
        }
        else if (Pos < -20)
        {
            return math.abs(Pos + 20);
        }
        else
        {
            return 0;
        }
    }
    Vector3[] vertices;
    Mesh mesh;
    MeshFilter meshFilter;
    MeshCollider meshCollider;
    int triangleIndex = 0;

    void Start()
    {
        System.Random Random = new System.Random(Seed);
        int ObstacleX = Random.Next(-LakeSize / 2 + 50, LakeSize / 2 - 50);
        int ObstacleZ = Random.Next(-LakeSize / 2 + 50, LakeSize / 2 - 50);
        triangleIndex = 0;
        mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();
        int VertexCount = LakeSize / GridSize + 1;
        vertices = new Vector3[VertexCount * VertexCount];
        for (int X = -LakeSize / 2; X <= LakeSize / 2; X += GridSize)
        {
            for (int Z = -LakeSize / 2; Z <= LakeSize / 2; Z += GridSize)
            {
                float Y = GetLakeFloorHeight(X, Z);
                vertices[((Z + LakeSize / 2) / GridSize) * VertexCount + ((X + LakeSize / 2) / GridSize)] = new Vector3(X, Y, Z);
            }
        }
        mesh.vertices = vertices;
        int[] triangles = new int[(LakeSize / GridSize) * (LakeSize / GridSize) * 6];
        for (int X = 0; X < LakeSize / GridSize; X++)
        {
            for (int Z = 0; Z < LakeSize / GridSize; Z++)
            {
                int i = Z * VertexCount + X;
                triangles[triangleIndex] = i + VertexCount;
                triangles[triangleIndex+1] = i + 1;
                triangles[triangleIndex+2] = i;
                triangles[triangleIndex+3] = i + VertexCount + 1;
                triangles[triangleIndex+4] = i + 1;
                triangles[triangleIndex+5] = i + VertexCount;
                triangleIndex += 6;
            }
        }
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;
    }
    void OnDrawGizmos()
    {

    }
}
