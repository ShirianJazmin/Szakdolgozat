using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Windows;

public class NewBehaviourScript : MonoBehaviour
{
    public float speed = 5.0f;

    public float rotationSpeed = 120.0f;

    private Rigidbody rb;

    // Footstep hanghoz
    public float footstepDelay = 0.4f;
    private float footstepTimer = 0f;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {

    }

    private void FixedUpdate()
    {
        float moveVertical = UnityEngine.Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * speed * Time.deltaTime * moveVertical);
        float moveHorizontal = UnityEngine.Input.GetAxis("Horizontal");

        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime * moveHorizontal);

        if (Mathf.Abs(moveVertical) > 0.1f)
        {
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0f)
            {
                AudioManager.instance.PlaySFX(AudioManager.instance.footsteps);
                footstepTimer = footstepDelay;
            }
        }
        else
        {
            footstepTimer = 0f;
        }

        //Vector3 movement = transform.forward * moveVertical * speed * Time.fixedDeltaTime;
        //rb.MovePosition(rb.position + movement);

        //float turn = Input.GetAxis("Horizontal") * rotationSpeed * Time.fixedDeltaTime;
        //Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
        //rb.MoveRotation(rb.rotation * turnRotation);
    }

}
