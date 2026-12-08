using UnityEngine;

public class DoorController : MonoBehaviour
{
    
    public float openHeight = 3f;
    public float speed = 2f;

    private bool isOpen = false;
    void Start()
    {
        
    }

  
    void Update()
    {
        if (isOpen) 
        { 
         transform.position = Vector3.MoveTowards(transform.position,
             new Vector3(transform.position.x, openHeight, transform.position.z),
             speed * Time.deltaTime);
        }

    }

    public void OpenDoor()
    {
        isOpen = true;
    }

}
