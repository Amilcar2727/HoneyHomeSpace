using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HexGridLayout : MonoBehaviour
{
    [Header("Grid Settings")]
    public Vector2Int gridSize = new Vector2Int(5, 5);

    [Header("Tile Settings")]
    public float outerSize = 1f;
    public float innerSize = 0f;
    public float height = 1f;
    public bool isFlatTopped = true;
    public Material material;

    [ContextMenu("Regenerate Grid")]
    public void RegenerateGrid()
    {
        // Destruye hijos existentes
        List<Transform> children = new List<Transform>();
        foreach (Transform child in transform)
            children.Add(child);

        foreach (Transform child in children)
            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);

        LayoutGrid();
    }


    private void Start()
    {
        RegenerateGrid();        
    }

    private void LayoutGrid()
    {
        for(int y=0; y < gridSize.y; y++)
        {
            for(int x=0; x<gridSize.x; x++)
            {
                GameObject tile = new GameObject($"Hex {x},{y}", typeof(HexRenderer));
                tile.transform.position = GetPositionForHexFromCoordinate(new Vector2Int(x, y));
                tile.transform.SetParent(transform, true);

                HexRenderer hexRenderer = tile.GetComponent<HexRenderer>();
                hexRenderer.outerSize = outerSize;
                hexRenderer.innerSize = innerSize;
                hexRenderer.height = height;
                hexRenderer.isFlatTopped = isFlatTopped;
                hexRenderer.material = material;
                hexRenderer.ApplyMaterial();
                hexRenderer.DrawMesh();

            }
        }
    }

    public Vector3 GetPositionForHexFromCoordinate(Vector2Int coordinate)
    {
        float xPos, zPos;
        float size = outerSize;

        if (!isFlatTopped)
        {
            float width = Mathf.Sqrt(3) * size;
            float height = 2f * size;
            float verticalDistance = height * 0.75f;
            float offset = (coordinate.y % 2 == 0) ? width / 2f : 0f;

            xPos = coordinate.x * width + offset;
            zPos = coordinate.y * verticalDistance;
        }
        else
        {
            float width = 2f * size;
            float height = Mathf.Sqrt(3) * size;
            float horizontalDistance = width * 0.75f;
            float offset = (coordinate.x % 2 == 0) ? height / 2f : 0f;

            xPos = coordinate.x * horizontalDistance;
            zPos = coordinate.y * height - offset;
        }

        return new Vector3(xPos, 0f, -zPos);
    }
}
