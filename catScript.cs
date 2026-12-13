using UnityEngine;
using UnityEngine.InputSystem;

public class catScript : MonoBehaviour
{
    public float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int h = 0;
        if (Keyboard.current.aKey.isPressed)
        {
            h = -1;
        }
        else if (Keyboard.current.dKey.isPressed) {
            h = 1;
        }

        transform.Translate(Vector2.right * h * speed * Time.deltaTime);
    }
}
