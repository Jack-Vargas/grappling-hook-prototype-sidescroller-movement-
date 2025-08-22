using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrappelingHook : MonoBehaviour
{

    public GrappleTargeting targeting;

    private DistanceJoint2D joint;

    public float range;

    // Start is called before the first frame update
    void Start()
    {
        joint = gameObject.GetComponent<DistanceJoint2D>();
        joint.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            joint.connectedAnchor = targeting.currentTarget.transform.position;
            joint.enabled = true;
            joint.distance = range; //make sure the "auto configure distance" box under distance joint isnt ticked
        }

        if (Input.GetKeyUp(KeyCode.E))
        {
            joint.enabled = false;
        }
    }
}
