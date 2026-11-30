using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
  
    public float distance = 3f;
    public DoorController doorController;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);



            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, distance))

                if (hit.collider.CompareTag("Button"))
                {
                    doorController.OpenDoor();
                }
        }
    }
}
