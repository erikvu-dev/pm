using UnityEngine;

public class Wallmovementscript : MonoBehaviour
{
    public float moveSpeed = 5f;

    void Start()
    {
        
    }

    
    void Update()
    {
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }
}
