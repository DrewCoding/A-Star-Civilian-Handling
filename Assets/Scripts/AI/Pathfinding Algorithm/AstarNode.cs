using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AstarNode : MonoBehaviour
{
    public Vector3 position;
    public List<AstarNode> neighbors = new List<AstarNode>();

    void Awake()
    {
        position = transform.position;
        foreach (AstarNode node in neighbors)
        {
            if (!node.neighbors.Contains(this))
            {
                node.neighbors.Add(this);
            }
        }
    }

    // Optionally, draw lines to neighbors for visualization in the Editor
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        foreach (AstarNode neighbor in neighbors)
        {
            Gizmos.DrawLine(transform.position, neighbor.transform.position);
        }
    }
}
