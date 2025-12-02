using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField]
    private GameObject[] Prefabs;


    [SerializeField]
    private int quantity = 10;

    private float delay = 0.4f;

    private float minX = -2f, maxX = 2f;

    private Queue<GameObject> pool = new Queue<GameObject>();

    [SerializeField]
    private GameObject CarsManager;


    void Awake()
    {
        for (int i = 0; i < quantity; i++)
        {
            int randomInt = Random.Range(0, Prefabs.Length);

            GameObject prefab = Instantiate(Prefabs[randomInt]);

            prefab.SetActive(false);

            prefab.transform.SetParent(CarsManager.transform);

            pool.Enqueue(prefab);
        }
    }


    void Start()
    {
        InvokeRepeating("ReleaseObj", delay, delay);
    }

    void ReleaseObj()
    {
        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();

            obj.transform.position = new Vector3(Random.Range(minX, maxX), transform.position.y, transform.position.z);

            obj.SetActive(true);
        }
    }


    public void ReturnToPool(GameObject obj)
    {
      obj.SetActive(false);
    pool.Enqueue(obj);

    }
}
