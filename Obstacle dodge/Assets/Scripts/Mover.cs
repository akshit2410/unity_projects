using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] float moveSpeed = 4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PrintInstruction();
    }

    // Update is called once per frame
    void Update()
    {

        MovePlayer();
        
    }

    void PrintInstruction()
    {
        Debug.Log("Welcome to the game.");
        Debug.Log("Use arrows or WASD on your keyboard to control your player.");
        Debug.Log("Don't bump into the obstacles.");

    }
    void MovePlayer()
    {
        float xValue = - Input.GetAxis("Vertical") * Time.deltaTime * moveSpeed;
        float yValue = 0;
        float zValue = Input.GetAxis("Horizontal") * Time.deltaTime * moveSpeed;

        transform.Translate(xValue, yValue, zValue);
    }
}
