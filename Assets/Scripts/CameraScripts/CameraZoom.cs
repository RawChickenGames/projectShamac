using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{

    [SerializeField] private float zoom_speed = 0.5f;
    [SerializeField] private float min_zoom = 1f;
    [SerializeField] private float max_zoom = 8f;

    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;  
        if (scroll != 0)
        {cam.orthographicSize -= Mathf.Sign(scroll)*zoom_speed;
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize,min_zoom,max_zoom);} 
    }
}
