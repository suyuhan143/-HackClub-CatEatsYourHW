using UnityEngine;

public class spawnHW : MonoBehaviour
{
    public GameObject homework;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float t = 0;
    int posOff = 18;
    int negOff = -18;
    void Start()
    {
        Instantiate(homework, transform.position, transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        if (t < 2) {
            t += Time.deltaTime;

        }
        else {
            t = 0;
            Instantiate(homework, new Vector3(Random.Range(transform.position.x + posOff, transform.position.x+negOff) , transform.position.y, 0), transform.rotation);
            //new Vector3(Random.Range(posOff, negOff)
        }
    }
}
