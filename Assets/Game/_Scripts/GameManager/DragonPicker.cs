using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class DragonPicker : MonoBehaviour
{

    public GameObject energyShieldPrefab;

    public int numEnergyShields = 3;

    public float energyShieldBottomY = -6f;

    public float energyShieldRadius = 1.5f;

    public List<GameObject> shieldList;

    public AudioSource audioSource;


    void Start()
    {
        for (int i = 1; i <= numEnergyShields; i++)
        {
            GameObject tShieldGo = Instantiate<GameObject>(energyShieldPrefab);
            tShieldGo.transform.position = new Vector3(0, energyShieldBottomY, 0);
            tShieldGo.transform.localScale = new Vector3(1 * i, 1 * i, 1 * i);

            shieldList.Add(tShieldGo);
        }
    }


    public void DragonEggDestroyed()
    {
        GameObject[] tDragonEggArray = GameObject.FindGameObjectsWithTag("Dragon Egg");
        foreach (GameObject tGO in tDragonEggArray)
        {
            Destroy(tGO);
        }

        int shieldIndex = shieldList.Count - 1;
        GameObject tShieldGO = shieldList[shieldIndex];
        shieldList.RemoveAt(shieldIndex);
        Destroy(tShieldGO);
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.Play();
        }

        if (shieldList.Count == 0)
        {
            Cursor.visible = true;
            SceneManager.LoadScene("_0Scene");
        }
    }
    
}
