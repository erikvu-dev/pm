using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float distance = 3f;
    private DoorController doorController;

    void Start()
    {
        doorController = FindObjectOfType<DoorController>();

        if (doorController == null)
        {
            Debug.LogError("could not find DoorController");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (Camera.main == null)
            { 
             Debug.LogError("Main camera not found");
             return;
            }

            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, distance))
            {
                Debug.Log("Hit object: " + hit.collider.name);

                if (hit.collider.CompareTag("Button"))
                {
                  Debug.Log("Button pressed");
                    if (doorController != null)
                    {
                    doorController.OpenDoor();
                    }
                }
            }
        }
    }
}
