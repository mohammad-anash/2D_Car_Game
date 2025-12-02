using UnityEngine;

public class BG : MonoBehaviour
{
    [SerializeField]
    private float speed = 0.5f;

    private Vector2 OffSet;


    private Renderer render;

    void Awake()
    {
        render = GetComponent<Renderer>();
    }

    void Update()
    {
        OffSet = new Vector2(0f, Time.time * speed);
        render.material.mainTextureOffset = OffSet;
    }
}
