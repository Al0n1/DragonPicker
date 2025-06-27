using UnityEngine;

public class DragonEgg : MonoBehaviour
{

    public static float bottomY = -30f;

    public AudioSource audioSource;

    private GameObject gameController;


    public void OnTriggerEnter(Collider other)
    {
        ParticleSystem ps = GetComponent<ParticleSystem>();
        var em = ps.emission;
        em.enabled = true;

        Renderer rend;
        rend = GetComponent<Renderer>();
        rend.enabled = false;

        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }


    void Update()
    {
        if (transform.position.y < bottomY)
        {
            Destroy(gameObject);

            gameController = GameObject.FindWithTag("GameController");
            DragonPicker apScript = gameController.GetComponent<DragonPicker>();
            apScript.DragonEggDestroyed();
        }
    }
    
}
