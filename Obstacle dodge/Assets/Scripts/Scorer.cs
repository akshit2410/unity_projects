using UnityEngine;

public class Scorer : MonoBehaviour
{
    int bumped = 1;
     private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Hit")
        {
            Debug.Log("Something bumped " + bumped++ + " times.");
        }
        
    }
}
