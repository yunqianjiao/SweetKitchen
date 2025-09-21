using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EggDrag : MonoBehaviour
{
    private Vector3 offset;
    private Camera cam;
    private Rigidbody rb;

    public bool isBeingDragged = false;

    void Start()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody>();
    }

    void OnMouseDown()
    {
        offset = transform.position - cam.ScreenToWorldPoint(
            new Vector3(Input.mousePosition.x, Input.mousePosition.y, cam.WorldToScreenPoint(transform.position).z)
        );
        isBeingDragged = true;
        rb.useGravity = false;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void OnMouseDrag()
    {
        Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, cam.WorldToScreenPoint(transform.position).z);
        Vector3 curPosition = cam.ScreenToWorldPoint(curScreenPoint) + offset;
        transform.position = curPosition;
    }

    void OnMouseUp()
    {
        isBeingDragged = false;
        rb.useGravity = true;
        rb.velocity = Vector3.down * 2f;
    }
}
