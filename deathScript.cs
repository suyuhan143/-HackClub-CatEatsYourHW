using UnityEngine;

public class deathScript : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void OnCollisionEnter2D(Collision2D collision) {
        Destroy(gameObject, 0.05f);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
