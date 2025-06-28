using YG;
using UnityEngine;


public class CheckConnect : MonoBehaviour
{

    void Start()
    {
        Debug.Log(YG2.isSDKEnabled);

        if (YG2.isSDKEnabled)
        {
            if (YG2.player.auth)
            {
                Debug.Log("Player is authenticated, proceeding with game logic.");
            }
            else
            {
                YG2.OpenAuthDialog();
                Debug.Log("Player is not authenticated, opening auth dialog.");
            }
        }
        else
        {
            Debug.Log("SDK is not enabled");
        }
    }


    void Update()
    {

    }

}
