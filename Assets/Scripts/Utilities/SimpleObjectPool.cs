using System.Collections.Generic;
using UnityEngine;

// Pool chico para reutilizar chispas de las lamparas sin crear basura en memoria
public sealed class SimpleObjectPool : MonoBehaviour
{
    public GameObject gameObjectToPool;
    public int poolSize = 5;
    private readonly List<GameObject> sparks = new();

    private void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var spark = Instantiate(gameObjectToPool, transform);
            spark.SetActive(false);
            sparks.Add(spark);
        }
    }

    public GameObject GetPooledGameObject()
    {
        for (int i = 0; i < sparks.Count; i++)
            if (!sparks[i].activeSelf) return sparks[i];
        return null;
    }
}
