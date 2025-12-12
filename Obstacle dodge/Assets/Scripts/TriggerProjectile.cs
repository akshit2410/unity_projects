using UnityEngine;

public class TriggerProjectile : MonoBehaviour
{
    [SerializeField] GameObject[] projectiles;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            foreach (GameObject projectile in projectiles)
            {
                projectile.SetActive(true);
                if (projectile.tag == "Drop Object")
                {
                    projectile.GetComponent<MeshRenderer>().enabled = true;
                    projectile.GetComponent<Rigidbody>().useGravity = true;
                }
            }
            // Destroy(gameObject);
        }
    }
}
