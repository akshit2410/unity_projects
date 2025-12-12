using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    int runOnce = 0;
    void Update()
    {
        
        GameObject startGameObject = gameObject.tag == "StartGame" ? gameObject : null;
        if (Time.time > 2f && startGameObject != null && runOnce == 0)
        {
            Destroy(startGameObject);
            runOnce++;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.material.color = Color.red;
            gameObject.tag = "Hit";
        }
    }   
}
