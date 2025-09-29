using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        Vector3 movement = Vector3.zero;

        if (Input.GetKey(KeyCode.A))
        {
            movement.x = -1; // Mover a la izquierda
        }
        else if (Input.GetKey(KeyCode.D))
        {
            movement.x = 1; // Mover a la derecha
        }

        transform.position += movement * speed * Time.deltaTime;
    }
}
