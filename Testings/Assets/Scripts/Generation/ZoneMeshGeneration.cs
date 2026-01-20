using System.Collections.Generic;
using GD.MinMaxSlider;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class ZoneMeshGeneration : MonoBehaviour
{
    [Header("Grid Parameters")]
    [SerializeField] private float cellSize = 1f;

    [Header("Main Zone")]
    [SerializeField] private MainZone mainZone;

    [Header("SubZone Parameters")]
    [SerializeField] private bool randomizePositions = true;

    private Vector3[] vertices;

    void Start()
    {
        GenerateMainZoneVertices();
        GenerateSubZones();
    }

    void GenerateMainZoneVertices()
    {
        int width = Mathf.CeilToInt(mainZone.size.x);
        int depth = Mathf.CeilToInt(mainZone.size.y);

        vertices = new Vector3[(width + 1) * (depth + 1)];

        int v = 0;
        for (int z = 0; z <= depth; z++)
        {
            for (int x = 0; x <= width; x++)
            {
                vertices[v++] = new Vector3(x * cellSize, 0, z * cellSize);
            }
        }
    }

    void GenerateSubZones()
    {
        int mainWidth = Mathf.CeilToInt(mainZone.size.x);
        int mainDepth = Mathf.CeilToInt(mainZone.size.y);

       for (int i = 0; i < mainZone.subZones.Count; i++)
       { SubZone sub = mainZone.subZones[i];
            float randomWidth = Random.Range(sub.size.x, sub.size.y); 
            float randomDepth = Random.Range(sub.size.x, sub.size.y); 
            Vector2 randomSize = new Vector2(randomWidth, randomDepth);
            
            Vector2 position = sub.position;

            if (randomizePositions)
            {
                float maxX = mainZone.size.x - randomSize.x;
                float maxZ = mainZone.size.y - randomSize.y;

                position = new Vector2(
                    Random.Range(0f, maxX),
                    Random.Range(0f, maxZ)
                );
            }
            int startX = Mathf.FloorToInt(position.x);
            int startZ = Mathf.FloorToInt(position.y);
            int sizeX = Mathf.FloorToInt(randomSize.x);
            int sizeZ = Mathf.FloorToInt(randomSize.y);
            
            List<int> triangles = new List<int>();
            for (int z = startZ; z < startZ + sizeZ; z++)
            {
                for (int x = startX; x < startX + sizeX; x++)
                {
                    int i0 = z * (Mathf.CeilToInt(mainZone.size.x) + 1) + x;

                    int[] quad =
                    {
                        i0,
                        i0 + Mathf.CeilToInt(mainZone.size.x) + 1,
                        i0 + 1,
                        i0 + 1,
                        i0 + Mathf.CeilToInt(mainZone.size.x) + 1,
                        i0 + Mathf.CeilToInt(mainZone.size.x) + 2
                    };

                    triangles.AddRange(quad);
                }
            }
            if (triangles.Count == 0) continue;

            GameObject subGO = new GameObject($"SubZone_{i}");
            subGO.transform.SetParent(transform);
            subGO.transform.localPosition = Vector3.zero;
            subGO.transform.localRotation = Quaternion.identity;

            Mesh mesh = new Mesh
            {
                vertices = vertices,
                triangles = triangles.ToArray()
            };
            mesh.RecalculateNormals();

            subGO.AddComponent<MeshFilter>().mesh = mesh;
            subGO.AddComponent<MeshRenderer>().material = sub.material;
        }
    }
    private void OnDrawGizmos()
    {
        if (mainZone != null)
        {
            Gizmos.color = new Color(0f, 0f, 1f, 0.2f);
            Gizmos.DrawCube(new Vector3(mainZone.size.x / 2f, 0f, mainZone.size.y / 2f),
                            new Vector3(mainZone.size.x, 0.1f, mainZone.size.y));

            if (mainZone.subZones != null)
            {
                foreach (var sub in mainZone.subZones)
                {
                    Vector2 pos = sub.position;
                    if (randomizePositions)
                    {
                        float maxX = mainZone.size.x - sub.size.x;
                        float maxZ = mainZone.size.y - sub.size.y;
                        pos = new Vector2(Random.Range(0f, maxX), Random.Range(0f, maxZ));
                    }
                    Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
                    Gizmos.DrawCube(new Vector3(pos.x + sub.size.x / 2f, 0f, pos.y + sub.size.y / 2f),
                                    new Vector3(sub.size.x, 0.1f, sub.size.y));
                }
            }
        }
    }
}

[System.Serializable]
public class SubZone
{
    public Vector2 position;
    
    [MinMaxSlider(0f, 200f)] public Vector2 size; 
    public Material material;
}
[System.Serializable]
public class MainZone
{
    public Vector2 size;  
    public List<SubZone> subZones;
}
