using Unity.Entities;
using Unity.Mathematics;

// Компонент-маркер для нашего чанка террейна
public struct TerrainChunk : IComponentData { }

// Буфер для хранения позиций вершин (float3)
// [InternalBufferCapacity(0)] выносит данные из чанка в отдельную память, что полезно для больших массивов[reference:1]
[InternalBufferCapacity(0)]
public struct VertexPosition : IBufferElementData
{
    public float3 Value;
}

// Буфер для хранения индексов треугольников (int)
[InternalBufferCapacity(0)]
public struct TriangleIndex : IBufferElementData
{
    public int Value;
}

public struct TerrainChunkRendered : IComponentData { }