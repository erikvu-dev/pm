using UnityEngine;

public class Movementscript : MonoBehaviour
{
    public float moveSpeed = 5f;

    void Start()
    {
        
    }

    
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        transform.position += move * moveSpeed * Time.deltaTime;


    }
}
