using UnityEngine;

public class ColorScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Color randomColor = new Color(
            Random.value,  // red  
            Random.value,  // green
            Random.value   // blue
        );

        GetComponent<SpriteRenderer>().color = randomColor;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
