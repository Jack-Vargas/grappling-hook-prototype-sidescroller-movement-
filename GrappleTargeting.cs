using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GrappleTargeting : MonoBehaviour
{
    public List<GameObject> targets = new List<GameObject>();
    public GameObject currentTarget;
    private float currentDistance;
    private float checkDistance;

    public GameObject targetingVisual;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "hookable")
        {
            targets.Add(collision.gameObject);

            if (currentTarget == null)
            {
                currentTarget = collision.gameObject;
                targetingVisual.SetActive(true);
            }
        }
    }

    public void Update()
    {
        if (currentTarget != null)
        {
            Vector3 temp = transform.position - currentTarget.transform.position;
            currentDistance = Mathf.Abs(temp.x) + Mathf.Abs(temp.y);

            targetingVisual.transform.position = currentTarget.transform.position;
        }

        for (int i = 0; i < targets.Count; i++)
        {
            if (targets[i] != currentTarget)
            {
                Vector3 temp = transform.position - targets[i].transform.position;
                checkDistance = Mathf.Abs(temp.x) + Mathf.Abs(temp.y);

                if (checkDistance < currentDistance)
                {
                    currentTarget = targets[i];
                }
            }
        }

    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "hookable")
        {
            targets.Remove(collision.gameObject);
        }

        if (targets.Count == 0)
        {
            currentTarget = null;
            targetingVisual.SetActive(false);
        }
    }
}
