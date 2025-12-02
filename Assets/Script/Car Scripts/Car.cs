using UnityEngine;

public class Car : MonoBehaviour
{
    [SerializeField]

    private float CarSpeed = 10.5f;

    private Spawner spawner;


    void Awake()
    {
        spawner = GameObject.FindGameObjectWithTag("CarSpawning").GetComponent<Spawner>();
    }


    void Update()
    {
        if (transform.position.y < -9)
        {
            spawner.ReturnToPool(gameObject);
        }

        Move();
    }

    void Move()
    {
        Vector3 pos = transform.position;
        pos.y -= CarSpeed * Time.deltaTime;
        transform.position = pos;
    }
}
