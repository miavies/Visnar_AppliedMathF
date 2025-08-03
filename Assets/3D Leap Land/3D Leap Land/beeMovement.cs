using UnityEngine;

public class BeeMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float verticalSpeed = 3f;
    public float rotationSpeed = 10f;

    void Update()
    {

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        float yInput = 0f;
        if (Input.GetKey(KeyCode.Space))        yInput = 1f;
        else if (Input.GetKey(KeyCode.LeftControl)) yInput = -1f;


        Vector3 movement = new Vector3(horizontal, 0, vertical);
        Vector3 verticalMovement = new Vector3(0, yInput * verticalSpeed * Time.deltaTime, 0);

        if (movement.magnitude > 0.1f)
        {
            Vector3 move = movement.normalized * moveSpeed * Time.deltaTime;
            transform.Translate(move, Space.World);


            Quaternion targetRotation = Quaternion.LookRotation(-move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }


        if (Mathf.Abs(yInput) > 0f)
        {
            transform.Translate(verticalMovement, Space.World);
        }
    }
}
