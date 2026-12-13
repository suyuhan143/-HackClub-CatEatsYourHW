using UnityEngine;
using UnityEngine.UI;
public class eatScript : MonoBehaviour
{
    public Sprite normal;
    public Sprite eat;
    public Text hw;
    int score = 0;
    

    private SpriteRenderer spriteRenderer;

    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        hw.text = "homeworks eaten: 0";

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        score += 1;
        hw.text = "homeworks eaten: " + score;

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
       
        spriteRenderer.sprite = eat;
        
    }

    void OnTriggerExit2D(Collider2D collision)
    {

        
        spriteRenderer.sprite = normal;
            
        
        
    }

    // Update is called once per frame
    void Update()
    {

    }
}