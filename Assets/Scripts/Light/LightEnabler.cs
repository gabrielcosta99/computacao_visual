using UnityEngine;

public class LightEnabler : MonoBehaviour
{
    // Choose a key to toggle the light
    public KeyCode toggleKey = KeyCode.R;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Start with the light disabled
        transform.GetComponent<Light>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            Light lightComponent = transform.GetComponent<Light>();
            lightComponent.enabled = !lightComponent.enabled;
        }

    }
}
