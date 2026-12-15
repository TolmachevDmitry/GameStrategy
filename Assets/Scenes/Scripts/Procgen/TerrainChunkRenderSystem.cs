using Unity.Entities;
using Unity.Mathematics;
using Unity.Collections;
using Unity.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.Transforms;

[UpdateInGroup(typeof(PresentationSystemGroup))]
public partial class TerrainChunkRenderSystem : SystemBase
{
    protected override void OnUpdate()
    {
        // Ищем сущности с нашими компонентами, у которых ЕЩЕ НЕТ метки об обработке
        var query = SystemAPI.QueryBuilder()
            .WithAll<TerrainChunk, VertexPosition, TriangleIndex, LocalToWorld>()
            .WithNone<TerrainChunkRendered>() // <-- Наша новая метка
            .Build();

        if (query.IsEmpty) return;

        var entities = query.ToEntityArray(Allocator.Temp);
        
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) { entities.Dispose(); return; }
        
        foreach (var entity in entities)
        {
            // 1. УДАЛЯЕМ старые компоненты рендера, которые создал Бейкер
            // (Если их нет, ECS просто проигнорирует команду удаления)
            EntityManager.RemoveComponent<MaterialMeshInfo>(entity);
            EntityManager.RemoveComponent<RenderMeshArray>(entity);
            EntityManager.RemoveComponent<RenderBounds>(entity);
            EntityManager.RemoveComponent<WorldRenderBounds>(entity);
            EntityManager.RemoveComponent<EntitiesGraphicsChunkInfo>(entity);
            EntityManager.RemoveComponent<ChunkWorldRenderBounds>(entity);
            EntityManager.RemoveComponent<PerInstanceCullingTag>(entity);

            // 2. Создаем меш
            var vertices = EntityManager.GetBuffer<VertexPosition>(entity);
            var triangles = EntityManager.GetBuffer<TriangleIndex>(entity);

            var mesh = new Mesh();
            mesh.name = $"TerrainChunk_{entity.Index}";
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.MarkDynamic();

            var vArray = new NativeArray<Vector3>(vertices.Length, Allocator.Temp);
            for (int i = 0; i < vertices.Length; i++) vArray[i] = vertices[i].Value;
            mesh.SetVertices(vArray);
            vArray.Dispose();

            var tArray = new NativeArray<int>(triangles.Length, Allocator.Temp);
            for (int i = 0; i < triangles.Length; i++) tArray[i] = triangles[i].Value;
            
            mesh.SetTriangles(tArray.ToArray(), 0);
            tArray.Dispose();

            mesh.RecalculateNormals();
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10000f); // Огромные границы

            // 3. Материал
            var material = new Material(shader);
            material.color = Color.green; 

            // 4. Добавляем компоненты рендера заново
            var renderMeshDescription = new RenderMeshDescription(
                ShadowCastingMode.On, true, MotionVectorGenerationMode.Object, 1, 1, LightProbeUsage.Off, false);
            
            var renderMeshArray = new RenderMeshArray(new[] { material }, new[] { mesh });
            var materialMeshInfo = MaterialMeshInfo.FromRenderMeshArrayIndices(0, 0);

            RenderMeshUtility.AddComponents(entity, EntityManager, renderMeshDescription, renderMeshArray, materialMeshInfo);

            // Принудительно ставим огромный RenderBounds
            var hugeBounds = new RenderBounds { Value = new AABB { Center = float3.zero, Extents = new float3(10000f, 10000f, 10000f) } };
            EntityManager.SetComponentData(entity, hugeBounds);

            // 5. САМОЕ ВАЖНОЕ: Ставим метку, чтобы система больше не обрабатывала эту сущность
            EntityManager.AddComponent<TerrainChunkRendered>(entity);
            Debug.Log($"Меш создан! Вершин: {mesh.vertexCount}, Треугольников: {mesh.triangles.Length}, Границы: {mesh.bounds}");
        }
        entities.Dispose();
    }
}