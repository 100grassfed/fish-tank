using UnityEngine;

public class BlockSnap : MonoBehaviour
{
    public GameObject targetingInfo;
    private MouseTargeting targetingInfoScript;
    public GameObject prefabToSpawn;
    private bool snapping = false;

    //private bool beingGrabbed = false;

    void Start()
    {
        targetingInfoScript = targetingInfo.GetComponent<MouseTargeting>();
    }

    void Update()
    {
        if (targetingInfoScript.mouseDown && !snapping && targetingInfoScript.target != transform)
        {
            Instantiate(prefabToSpawn, new Vector3(transform.position.x, transform.position.y + 1, 0), transform.rotation, transform);
            Instantiate(prefabToSpawn, new Vector3(transform.position.x, transform.position.y - 1, 0), transform.rotation, transform);
            Instantiate(prefabToSpawn, new Vector3(transform.position.x + 1, transform.position.y, 0), transform.rotation, transform);
            Instantiate(prefabToSpawn, new Vector3(transform.position.x - 1, transform.position.y, 0), transform.rotation, transform);
            snapping = true;
        }
        else if (!targetingInfoScript.mouseDown && snapping)
        {
            foreach (Transform child in transform)
            {
                if (child.name == "Snapping Area(Clone)")
                {
                    Destroy(child.gameObject);
                }
            }
            snapping = false;
        }

    }
}
