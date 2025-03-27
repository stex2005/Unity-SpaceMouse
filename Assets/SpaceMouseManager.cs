using UnityEngine;
using System;
using System.Reflection;
using UnityEngine.InputSystem;
using SpaceNavigatorDriver;

public class SpaceMouseManager : MonoBehaviour
{
    [SerializeField]
    private GameObject targetObject;
    [SerializeField]
    private bool CubeView = true;
    [SerializeField]
    private bool lockTranslation = false;
    [SerializeField]
    private bool lockRotation = false;
    // Reference to the SpaceMouseInputActions asset
    private ObjectManager objectManager;
    private Vector3 translation;

    public float cycleDuration = 1.0f; // Duration of each cycle in seconds
    private float elapsedTime = 0f;

    public float translationGain = 1.0f;
    public float translationDeadband = 0.001f;

    public float rotationGain = 1.0f;
    public float rotationDeadband = 0.001f;

    //void Start()
    //{
    //    Type wireless = typeof(SpaceNavigatorWirelessHID);
    //    System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(wireless.TypeHandle);

    //    Type wired = typeof(SpaceNavigatorHID);
    //    System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(wired.TypeHandle);
    //}

    public void FixedUpdate()
    {
        if (!lockTranslation)
        {
            Vector3 translationInput = SpaceNavigatorHID.current.Translation.ReadValue();  // Get the full translation vector (X, Y, Z)

            // Apply the boost
            translationInput *= translationGain;

            // Apply deadband to ignore small inputs
            translationInput = new Vector3(
                Mathf.Abs(translationInput.x) < translationDeadband ? 0f : translationInput.x,
                Mathf.Abs(translationInput.y) < translationDeadband ? 0f : translationInput.y,
                Mathf.Abs(translationInput.z) < translationDeadband ? 0f : translationInput.z
            );

            // Move the object in the local or world space depending on CubeView
            if (CubeView)
            {
                // Local space movement
                // Convert the translation from local space to world space, then apply it.
                Vector3 localMovement = targetObject.transform.TransformDirection(translationInput);
                targetObject.transform.position += localMovement;
            }
            else
            {
                // Global (world space) movement
                targetObject.transform.position += translationInput;
            }
        }


        if (!lockRotation)
        {
            Vector3 rotationInput = SpaceNavigatorHID.current.Rotation.ReadValue();  // Get the full rotation vector (X, Y, Z)

            // Apply the boost
            rotationInput *= rotationGain;

            // Apply deadband to ignore small inputs
            rotationInput = new Vector3(
                Mathf.Abs(rotationInput.x) < rotationDeadband ? 0f : rotationInput.x,
                Mathf.Abs(rotationInput.y) < rotationDeadband ? 0f : rotationInput.y,
                Mathf.Abs(rotationInput.z) < rotationDeadband ? 0f : rotationInput.z
            );

            // Convert the rotation input to a Quaternion for direct application to rotation
            // Use the boosted values as Euler angles (in degrees)
            Quaternion rotationDelta = Quaternion.Euler(rotationInput);

            // Apply the rotation
            if (CubeView)
            {
                // Apply rotation locally
                targetObject.transform.rotation *= rotationDelta;
            }
            else
            {
                // Apply rotation in world space
                targetObject.transform.rotation = rotationDelta * targetObject.transform.rotation;
            }
        }

        elapsedTime += Time.deltaTime;

        if (elapsedTime >= cycleDuration)
        {
            Debug.Log(SpaceNavigatorHID.current.Translation.ReadValue());
            Debug.Log(SpaceNavigatorHID.current.Rotation.ReadValue());
            elapsedTime -= cycleDuration; // Reset timer while preserving excess time
        }




        //if (HorizonLock)
        //{
        //    // This method keeps the horizon horizontal at all times.
        //    // Perform azimuth in world coordinates.
        //    transform.Rotate(Vector3.up, SpaceNavigatorHID.current.Rotation.ReadValue().y, Space.World);
        //    // Perform pitch in local coordinates.
        //    transform.Rotate(Vector3.right, SpaceNavigatorHID.current.Rotation.ReadValue().x, Space.Self);
        //}
        //else
        //{
        //    transform.Rotate(SpaceNavigatorHID.current.Rotation.ReadValue(), Space.Self);
        //}
    }

}
