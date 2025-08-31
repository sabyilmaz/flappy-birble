using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float flapStrength = 10f;
    public LogicScript logic;
    public bool birdIsAlive = true;


    void Start()
    {
        birdIsAlive=true;
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && birdIsAlive)
        {
            gameObject.GetComponent<Rigidbody2D>().linearVelocityY = flapStrength;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        kill();
    }

    public void kill()
    {
        logic.gameOver();
        birdIsAlive = false;
    }
}
