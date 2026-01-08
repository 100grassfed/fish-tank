using UnityEngine;

public class MouseTargeting : MonoBehaviour
{
    public bool mouseDown = false;
    private bool grabbing = false;
    private bool snapping = false;
    
    public Transform target;
    LayerMask ignoreLayers;

    Vector3 wallHitPoint;

    void Update()
    {
        Camera cam = Camera.main;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit[] hits = Physics.RaycastAll(ray, 100f);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            
        isMouseDown();

        // Loop through hits in order
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("Wall"))
            {
                //Saves the wall hit point for other scripts to use
                wallHitPoint = hit.point;
            }

            if (hit.collider.CompareTag("Grabbable") && mouseDown && !grabbing)
            {
                //Saves the target to be moved
                target = hit.transform;

                //Indicates that the object is being grabbed
                grabbing = true;
            }

            if (hit.collider.CompareTag("Snapping") && mouseDown)
            {
                //Sets the target position to the snapping point
                target.position = new Vector3(hit.transform.position.x, hit.transform.position.y, 0);
                snapping = true;
            }
            else if (mouseDown && !snapping && target != null)
            {
                //Sets the target position to the mouse position
                target.position = new Vector3(wallHitPoint.x, wallHitPoint.y, 0);
            }

            if (hits.Length < 2)
            {
                snapping = false;
            }
        }

    }

    void isMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mouseDown = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            target = null;
            mouseDown = false;
            grabbing = false;
            snapping = false;
        }
    }
}
