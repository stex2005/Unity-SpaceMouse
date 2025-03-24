using UnityEngine;
using _3D
//using 3Dconnexion; // Assuming the SDK provides a 3Dconnexion namespace (adjust if necessary)

public class SpaceMouseManager : MonoBehaviour
{
    private Vector3 position = Vector3.zero;
    private Quaternion rotation = Quaternion.identity;

    // SpaceMouse input variables (these names may vary based on the SDK)
    private Vector3 moveInput;
    private Vector3 rotateInput;

    // Update is called once per frame
    void Update()
    {
        // Poll SpaceMouse input (this may vary depending on the SDK)
        //moveInput = SpaceMouse.GetTranslation();  // Replace with SDK-specific call
        //rotateInput = SpaceMouse.GetRotation();  // Replace with SDK-specific call

        // Control the object's position
        position += moveInput * Time.deltaTime;

        // Control the object's rotation
        rotation = Quaternion.Euler(rotateInput * Time.deltaTime) * rotation;

        // Apply the position and rotation to the object
        transform.position = position;
        transform.rotation = rotation;
    }
}
