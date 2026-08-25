using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBase : MonoBehaviour
{
    private Vector3 startPos;
    [SerializeField] private GameObject getOnRoot;
    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float offset = Mathf.Sin(Time.time * 1f) * -2f;
        transform.position = startPos + new Vector3(0, 0, offset);
    }

   private void OnTriggerEnter(Collider other)
    {
        other.transform.parent = getOnRoot.transform;
    }

    private void OnTriggerExit(Collider other)
    {
        other.transform.parent = null;
    }
}

