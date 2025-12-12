using UnityEngine;

public class Droper : MonoBehaviour
{
    [SerializeField] float timeToWait = 2f;
    MeshRenderer droppingObjectMeshRenderer;
    Rigidbody droppingObjectRigidBody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        droppingObjectMeshRenderer = GetComponent<MeshRenderer>();
        droppingObjectRigidBody = GetComponent<Rigidbody>();
        droppingObjectMeshRenderer.enabled = false;
        droppingObjectRigidBody.useGravity = false;
    }

    // Update is called once per frame
    void Update()
    {
        // float timeElapased = Time.time;
        // // Debug.Log("Time elapsed from the game start: " + timeElapased);
        // if (timeElapased > timeToWait)
        // {
            // droppingObjectMeshRenderer.enabled = true;
            // droppingObjectRigidBody.useGravity = true;
        // }
    }
}
