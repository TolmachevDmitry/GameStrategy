using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;
using System;
using Random = UnityEngine.Random;

public class TerrainChunkAuthoring : MonoBehaviour
{
    public int SquaresPerQuadrant = 5;
    public float SquareSize = 1f;
    public int CellPerSquare = 20;
}

public class TerrainChunkBaker : Baker<TerrainChunkAuthoring>
{
    // Function of using of Noise
    public override void Bake(TerrainChunkAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent<TerrainChunk>(entity);

        var vertices = AddBuffer<VertexPosition>(entity);
        var triangles = AddBuffer<TriangleIndex>(entity);

        // Generation of initial grid
        int squaresPerQuadrant = authoring.SquaresPerQuadrant;
        float squareSize = authoring.SquareSize;

        Basic2DPerlinNoise perlin = new Basic2DPerlinNoise(squaresPerQuadrant, squareSize, authoring.CellPerSquare);
        float[,] Y = perlin.calculateNoise();

        int height = Y.GetLength(0);
        int width  = Y.GetLength(1);

        float d = squareSize / authoring.CellPerSquare;

        // 1. We're generation only unique vertices (grid (w+1) x (h+1))
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                vertices.Add(new VertexPosition { Value = new float3(j * d, Y[j, i], i * d) });
            }
        }

        // 2. We're generation triangles
        for (int z = 0; z < height - 1; z++)
        {
            for (int x = 0; x < width - 1; x++)
            {
                int bl = z * width + x;         // bottom-left
                int br = bl + 1;                // bottom-right
                int tl = bl + width;            // top-left
                int tr = tl + 1;                // top-right

                // Треугольник 1: bl -> tl -> br
                triangles.Add(new TriangleIndex { Value = bl });
                triangles.Add(new TriangleIndex { Value = tl });
                triangles.Add(new TriangleIndex { Value = br });

                // Треугольник 2: tl -> tr -> br
                triangles.Add(new TriangleIndex { Value = tl });
                triangles.Add(new TriangleIndex { Value = tr });
                triangles.Add(new TriangleIndex { Value = br });
            }
        }
    }
}