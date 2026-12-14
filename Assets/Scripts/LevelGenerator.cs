using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    [Header("Настройка чанков")]
    public Chunk startChunk;
    public List<Chunk> chunkPrefabs;
    public int initialChunkCounts = 4;

    [Header("Настройка движения чанков")]
    public float moveSpeed = 7f;
    public float despawnX = -25f;

    private List<Chunk> activeChunk = new List<Chunk>();
    private List<Chunk> chunkPool = new List<Chunk>();

    private void Start()
    {
        foreach (var prefab in chunkPrefabs)
        {
            for(int i=0; i < 2; i++)
            {
                Chunk obj = Instantiate(prefab, transform);
                obj.gameObject.SetActive(false);
                chunkPool.Add(obj);
            }
        }

        if (startChunk != null)
        {
            activeChunk.Add(startChunk);
        }

        for(int i=0; i < initialChunkCounts; i++)
        {
            SpawnNextChunk();
        }
    }

    private void Update()
    {
        for (int i = 0; i < activeChunk.Count; i++)
        {
            activeChunk[i].transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        }

        if (activeChunk.Count > 0 && activeChunk[0].endPoint.position.x < despawnX) 
        {
            RecycleFirstChunk();
            SpawnNextChunk();
        }
    }

    private void SpawnNextChunk()
    {
        Chunk nextChunk = GetRandomChunkFromPool();
        if (nextChunk == null) return;

        nextChunk.gameObject.SetActive(true);
        
        if (activeChunk.Count > 0)
        {
            Chunk lastChunk = activeChunk[activeChunk.Count - 1];
            Vector3 offset = nextChunk.transform.position - nextChunk.startPoint.position;
            nextChunk.transform.position = lastChunk.endPoint.position + offset;
        }
        else
        {
            nextChunk.transform.position = Vector3.zero;
        }
        
        activeChunk.Add(nextChunk);
    
    }


    private void RecycleFirstChunk()
    {
        Chunk oldestChunk = activeChunk[0];
        activeChunk.RemoveAt(0);

        oldestChunk.gameObject.SetActive(false);

        if(oldestChunk != startChunk)
        {
            chunkPool.Add(oldestChunk);
        }
    }

    private Chunk GetRandomChunkFromPool()
    {
        List<Chunk> avalilable = chunkPool.FindAll(c => !c.gameObject.activeInHierarchy);
        if (avalilable.Count == 0) return null;

        int randomIndex = Random.Range(0, avalilable.Count);
        Chunk chosen = avalilable[randomIndex];
        chunkPool.Remove(chosen);
        return chosen;
    }
}
