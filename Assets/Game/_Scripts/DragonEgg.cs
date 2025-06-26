using UnityEngine;

public class DragonEgg : MonoBehaviour
{

    public static float bottomY = -30f;


    public void OnTriggerEnter(Collider other)
    {
        ParticleSystem ps = GetComponent<ParticleSystem>();
        var em = ps.emission;
        em.enabled = true;

        Renderer rend;
        rend = GetComponent<Renderer>();
        rend.enabled = false;
    }


    void Update()
    {
        if (transform.position.y < bottomY)
        {
            Destroy(gameObject);
            DragonPicker apScript = Camera.main.GetComponent<DragonPicker>();
            apScript.DragonEggDestroyed();
        }
    }
    
}
