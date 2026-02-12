using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{

    public Transform OrigineTir;
    public float distanceTir = 100f;

    public ParticleSystem tirParticule;
    public AudioSource audioSource;

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            RaycastHit hit;
            Vector3 direction = OrigineTir.forward;
            if(Physics.Raycast(OrigineTir.position, OrigineTir.forward, out hit, distanceTir))
            {
                if(hit.transform.CompareTag("Target") || hit.transform.root.CompareTag("Target"))
                {
                    Destroy(hit.transform.root.gameObject);
                }
            }
        }
    }
}
