using UnityEngine;
using System.Collections;

// TODO(F003): replace the removed GUIText with a uGUI readout for development builds.
public class FPSViewer : MonoBehaviour
{
    public float updateInterval = 0.5F;

    #region PERSISTENT SINGLETON STUFF

    //Private reference only this class can access
    private static FPSViewer instance;

    //Public reference the other classes will use
    public static FPSViewer Instance
    {
        get
        {
            //If instance hasn't been set yet, grab it from the scene
            //This will only happen the first time this reference is used
            if (instance == null)
                instance = GameObject.FindAnyObjectByType<FPSViewer>();

            //Tells Unity not to destroy this object when loading a new scene
            DontDestroyOnLoad(instance.gameObject);

            return instance;
        }
    }


    void Awake()
    {
        if (instance == null)
        {
            //If I am the first instance, make me the singleton
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            //If a singleton already exists and you find another reference in scene, destroy it!
            if (this != instance)
                Destroy(this.gameObject);
        }
    }

    #endregion
}
