using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{

    [SerializeField]
    private float minX = -3f, maxX = 3f;


    [SerializeField]
    private float speed = 5.5f;



    void FixedUpdate()
    {

        float moveHorizontal = Input.GetAxisRaw("Horizontal");

        Vector3 pos = transform.position;

        pos.x += moveHorizontal * speed * Time.deltaTime;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);

        transform.position = pos;
    }


    void OnTriggerEnter2D(Collider2D target)
    {
        if (target.gameObject.CompareTag("Enemy"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

}