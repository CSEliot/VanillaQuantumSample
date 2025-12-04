using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MoveAgent : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var navMeshAgent = GetComponent<NavMeshAgent>();
        if(this.enabled)
            navMeshAgent.SetDestination(new Vector3(31.5252571f, 5.93732548f, 64.9884872f));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
