using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ddibyPlayerScript : MonoBehaviour
{
    public Vector3 spawn;

    public Vector3 rightMoveForce;
    public Vector3 leftMoveForce;
    public Vector3 upMoveForce;
    public Vector3 downMoveForce;

    public Vector3 blink;
    public Vector3 blinkUp;
    public Vector3 blinkDown;


    public Vector3 leftProjectileOffset;

    public GameObject leftProjectilePrefab;
    public GameObject flash;

    public GameObject gameManagerObject;
    public GameObject playerPrefab;
    public GameObject camerafr;
    public GameObject blinkIcon;

    public int hp;
    public int playerFacing;
    public float blinkCooldown;
    public float blinkUse;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.D))
        {
            playerFacing = 1;
            //  GetComponent<Rigidbody2D>().AddForce(rightMoveForce);
            gameObject.GetComponent<Transform>().position += rightMoveForce;
        }
        if (Input.GetKey(KeyCode.A))
        {
            playerFacing = -1;
            gameObject.GetComponent<Transform>().position += leftMoveForce;
            //  GetComponent<Rigidbody2D>().AddForce(leftMoveForce);
        }
        if (Input.GetKey(KeyCode.S))
        {
            //  GetComponent<Rigidbody2D>().AddForce(downMoveForce);
            gameObject.GetComponent<Transform>().position += downMoveForce;
        }
        if (Input.GetKey(KeyCode.W))
        {
            //  GetComponent<Rigidbody2D>().AddForce(upMoveForce);
            gameObject.GetComponent<Transform>().position += upMoveForce;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
    }
}
