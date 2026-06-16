using UnityEngine;

public class SyncSprite : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<SpriteRenderer>().sprite = transform.parent.Find("Sprite").GetComponent<SpriteRenderer>().sprite;
    }
}
