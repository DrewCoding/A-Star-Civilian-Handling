using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class NPCInstantiate : MonoBehaviour
{
    [SerializeField] Pathfinder pathfinder;
    [SerializeField] Transform[] npcPrefabs;
    [SerializeField] int maxNPCsInScene = 20;
    AIWalkerController walker;
    // Start is called before the first frame update
    void Start()
    {
        AstarNode startNode = pathfinder.getAllNodes()[(int)Random.Range(0f, pathfinder.getAllNodes().Length)];
        
        summonNPC(npcPrefabs[0], startNode, pathfinder.getAllNodes()[(int)Random.Range(0f, pathfinder.getAllNodes().Length)], startNode.transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.childCount > maxNPCsInScene)
        {
            Debug.Log("You have reached the limit of NPCs in the scene.");
        }
    }

    void summonNPC(Transform npcPrefab, AstarNode start, AstarNode end, Vector3 spawnPosition)
    {
        Transform npc = Instantiate(npcPrefab, spawnPosition, transform.rotation, this.transform);
        walker = npc.GetComponent<AIWalkerController>();
        walker.pathfinder = pathfinder;
        walker.startNode = start;
        walker.goalNode = end;
    }
}
