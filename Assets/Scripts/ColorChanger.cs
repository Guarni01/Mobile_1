using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ColorChanger : MonoBehaviour
{
    Renderer myRenderer;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRenderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            float rValue = Random.Range(0f, 1f);
            float gValue = Random.Range(0f, 1f);
            float bValue = Random.Range(0f, 1f);

            myRenderer.material.color = new Color(rValue, gValue, bValue);
        }
    }
}
