using Unity.Entities;
using Unity.Mathematics;
using Unity.Burst;

// Система, которая изменяет высоту вершин (пример)
[BurstCompile]
[DisableAutoCreation]
public partial struct TerrainChunkDeformSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        // Планируем Job для параллельного изменения вершин
        var job = new DeformJob { Time = (float)SystemAPI.Time.ElapsedTime };

        state.Dependency = job.ScheduleParallel(state.Dependency);
    }
}

[BurstCompile]
[DisableAutoCreation]
public partial struct DeformJob : IJobEntity
{
    public float Time;

    public void Execute(ref DynamicBuffer<VertexPosition> vertices)
    {
        for (int i = 0; i < vertices.Length; i++)
        {
            var v = vertices[i];
            // Пример: добавляем синусоидальную волну к высоте (Y)
            v.Value.y = math.sin(v.Value.x + Time) * math.cos(v.Value.z + Time) * 0.5f;
            vertices[i] = v;
        }
    }
}