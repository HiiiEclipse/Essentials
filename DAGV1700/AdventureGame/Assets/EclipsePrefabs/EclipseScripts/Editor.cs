
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using System.Collections.Generic;

public class GenerateTilemap3DColliders
{
    private const string GeneratedName = "Generated3DColliders";

    [MenuItem("Tools/Tilemap/Generate 3D Colliders")]
    public static void Generate()
    {
        GameObject selected = Selection.activeGameObject;

        if (selected == null)
        {
            Debug.LogError("Select your LevelBlocks Tilemap first!");
            return;
        }

        Tilemap tilemap = selected.GetComponent<Tilemap>();

        if (tilemap == null)
        {
            Debug.LogError("The selected object needs a Tilemap component!");
            return;
        }

        Transform old = tilemap.transform.Find(GeneratedName);

        if (old != null)
            Undo.DestroyObjectImmediate(old.gameObject);

        GameObject root = new GameObject(GeneratedName);
        Undo.RegisterCreatedObjectUndo(root, "Generate 3D Tilemap Colliders");

        root.transform.SetParent(tilemap.transform, false);
        root.layer = tilemap.gameObject.layer;

        BoundsInt bounds = tilemap.cellBounds;
        Vector3 cellSize = tilemap.cellSize;

        float depth = 0.2f;
        int count = 0;

        for (int z = bounds.min.z; z < bounds.max.z; z++)
        {
            HashSet<Vector3Int> remaining = new HashSet<Vector3Int>();

            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                for (int x = bounds.min.x; x < bounds.max.x; x++)
                {
                    Vector3Int cell = new Vector3Int(x, y, z);

                    if (tilemap.HasTile(cell))
                        remaining.Add(cell);
                }
            }

            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                for (int x = bounds.min.x; x < bounds.max.x; x++)
                {
                    Vector3Int start = new Vector3Int(x, y, z);

                    if (!remaining.Contains(start))
                        continue;

                    // Find the widest available rectangle.
                    int width = 0;

                    while (remaining.Contains(
                        new Vector3Int(x + width, y, z)))
                    {
                        width++;
                    }

                    // Expand the rectangle vertically.
                    int height = 1;

                    while (true)
                    {
                        bool canExpand = true;

                        for (int i = 0; i < width; i++)
                        {
                            if (!remaining.Contains(
                                new Vector3Int(x + i, y + height, z)))
                            {
                                canExpand = false;
                                break;
                            }
                        }

                        if (!canExpand)
                            break;

                        height++;
                    }

                    // Remove cells already covered.
                    for (int j = 0; j < height; j++)
                    {
                        for (int i = 0; i < width; i++)
                        {
                            remaining.Remove(
                                new Vector3Int(x + i, y + j, z));
                        }
                    }

                    // Calculate the collider position.
                    Vector3 first = tilemap.GetCellCenterLocal(start);

                    Vector3 last = tilemap.GetCellCenterLocal(
                        new Vector3Int(x + width - 1,
                                       y + height - 1, z));

                    Vector3 center = (first + last) * 0.5f;

                    // Create the 3D collider.
                    GameObject colliderObject =
                        new GameObject("3D Collider " + count);

                    Undo.RegisterCreatedObjectUndo(
                        colliderObject, "Create 3D Collider");

                    colliderObject.layer = tilemap.gameObject.layer;
                    colliderObject.transform.SetParent(root.transform, false);
                    colliderObject.transform.localPosition = center;

                    BoxCollider box =
                        colliderObject.AddComponent<BoxCollider>();

                    box.size = new Vector3(
                        width * cellSize.x,
                        height * cellSize.y,
                        depth
                    );

                    count++;
                }
            }
        }

        Debug.Log("Generated " + count +
                  " 3D Box Colliders from your Tilemap!");
    }
}
