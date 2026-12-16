using UnityEngine;

public class Controls : MonoBehaviour
{
    public Rigidbody body;
    public GameObject bolt;
    private bool isGrounded = false;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            Debug.Log("Input read right");
            body.AddForce(new Vector3(5, 0, 0), ForceMode.Force);
        }

        else if (Input.GetKey(KeyCode.A))
        {
            Debug.Log("Input read left");
            body.AddForce(new Vector3(-5, 0, 0), ForceMode.Force);
        }

        if(Input.GetKeyDown(KeyCode.Space) && isGrounded == true)
        {
            Debug.Log("Input read jump");
            body.AddForce(new Vector3(0, 10, 0), ForceMode.Impulse);
            isGrounded = false;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            ShootBolt();
        }
    }

    public void ShootBolt()
    {
        Instantiate(bolt, gameObject.transform.position, gameObject.transform.rotation);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && isGrounded == false)
        {
            isGrounded = true;
        }
    }
}
