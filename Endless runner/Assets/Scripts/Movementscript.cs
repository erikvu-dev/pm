using UnityEngine;

public class Movementscript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    void Start()
    {
        
    }

    
    void Update()
    {
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

        float x = Input.GetAxis("Horizontal");

        transform.Translate(Vector3.right * x * moveSpeed * Time.deltaTime);

        float y = Input.GetAxis("Vertical");
        new Vector3(transform.position.x, jumpForce, transform.position.z);

    }
}
