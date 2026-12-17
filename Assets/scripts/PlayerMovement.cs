

using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float acceleration = 50f;
    public float topSpeed = 10f;
    public bool clamping;
    public float jumpForce = 10f;
    private Rigidbody rb;
    public bool isGrounded;
    public bool movmentenabled;
    public bool walking;
    public bool running;
    public bool canjump = true;
    public float jumpcooldown = 4f;
    public TMPro.TMP_Text jumpcooldowntext;
    void Start()
    {
        movmentenabled = true; 
        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {

        if (movmentenabled == true)
        {
            float moveHorizontal = Input.GetAxis("Horizontal");
            float moveVertical = Input.GetAxis("Vertical");

            Vector3 movement = Camera.main.transform.right * moveHorizontal + Camera.main.transform.forward * moveVertical;
            movement.y = 0;
            rb.AddForce(movement * acceleration);

            if (GetComponent<dash>().dashing == true)
            {
                clamping = false;
            }
            else
            {
                clamping = true;
            }

            if (clamping)
            {
                rb.linearVelocity = new Vector3(
                Mathf.Clamp(rb.linearVelocity.x, -topSpeed, topSpeed),
                rb.linearVelocity.y,
                Mathf.Clamp(rb.linearVelocity.z, -topSpeed, topSpeed)

            );
            }
            if (canjump == true)
            { 
                if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
                {
                    rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                    isGrounded = false;
                    StartCoroutine(canjumpcooldown());
                    StartCoroutine(jumptext());
                }
            }
            if (Input.GetKey(KeyCode.LeftShift) == true)
            {
                running = true;
                walking = false;
            }
            if (Input.GetKey(KeyCode.LeftShift) == false)
            {
                running = false;
                walking = true;
            }
            if (running == true)
            {  
                
                
                topSpeed = 17f;
            

                if (isGrounded == false)
                {
                    topSpeed = 15f;
                }
             
            }
            if (walking == true)
            {
            
                topSpeed = 10f;
                

                if (isGrounded == false)
                {
                    topSpeed = 8f;
                }
              
            }
        }
    }

        void OnCollisionEnter(Collision collision)
        {

            if (collision.gameObject.CompareTag("Ground"))
            {
                isGrounded = true;

            }
        }
         IEnumerator jumptext()
    {
        for(float i = 0f; i < jumpcooldown; i += Time.deltaTime)
        {
            jumpcooldowntext.text = (jumpcooldown - i).ToString("F1");
            yield return new WaitForEndOfFrame();
        }
    }
    IEnumerator canjumpcooldown()
    {
        canjump = false;
        yield return new WaitForSeconds(jumpcooldown);
        canjump = true;
    }
}