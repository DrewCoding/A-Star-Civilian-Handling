using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    [SerializeField] AstarNode[] nodes;

    public List<AstarNode> FindPath(AstarNode startNode, AstarNode goalNode)
    {
        List<AstarNode> openSet = new List<AstarNode>();
        HashSet<AstarNode> closedSet = new HashSet<AstarNode>();

        openSet.Add(startNode);

        Dictionary<AstarNode, AstarNode> cameFrom = new Dictionary<AstarNode, AstarNode>();

        Dictionary<AstarNode, float> gScore = new Dictionary<AstarNode, float>();
        gScore[startNode] = 0;

        Dictionary<AstarNode, float> fScore = new Dictionary<AstarNode, float>();
        fScore[startNode] = Vector3.Distance(startNode.position, goalNode.position);

        while (openSet.Count > 0)
        {
            AstarNode currentNode = openSet[0];
            foreach (AstarNode node in openSet)
            {
                if (fScore.ContainsKey(node) && fScore[node] < fScore[currentNode])
                {
                    currentNode = node;
                }
            }

            if (currentNode == goalNode)
            {
                return ReconstructPath(cameFrom, currentNode);
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            foreach (AstarNode neighbor in currentNode.neighbors)
            {
                if (closedSet.Contains(neighbor))
                {
                    continue;
                }

                float tentativeGScore = gScore[currentNode] + Vector3.Distance(currentNode.position, neighbor.position);

                if (!openSet.Contains(neighbor))
                {
                    openSet.Add(neighbor);
                }
                else if (tentativeGScore >= gScore[neighbor])
                {
                    continue;
                }

                cameFrom[neighbor] = currentNode;
                gScore[neighbor] = tentativeGScore;
                fScore[neighbor] = gScore[neighbor] + Vector3.Distance(neighbor.position, goalNode.position);
            }
        }

        return null; // Return null if no path is found
    }

    private List<AstarNode> ReconstructPath(Dictionary<AstarNode, AstarNode> cameFrom, AstarNode currentNode)
    {
        List<AstarNode> totalPath = new List<AstarNode> { currentNode };

        while (cameFrom.ContainsKey(currentNode))
        {
            currentNode = cameFrom[currentNode];
            totalPath.Insert(0, currentNode);
        }

        return totalPath;
    }

    public AstarNode[] getAllNodes()
    {
        return nodes;
    }
}
