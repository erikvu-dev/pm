using UnityEngine;

public class buttonscript : MonoBehaviour
{
  

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       bool MeshRenderer = true;
        if (Input.GetKeyDown(KeyCode.E))
        {
          bool MeshRenderer = false;

        }

    }
}
