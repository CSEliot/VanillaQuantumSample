using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MoveAgent : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var destinationLocation = GameObject.Find("Destination Cube").transform.position;
        var navMeshAgent = GetComponent<NavMeshAgent>();
        if(this.enabled)
            navMeshAgent.SetDestination(destinationLocation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
