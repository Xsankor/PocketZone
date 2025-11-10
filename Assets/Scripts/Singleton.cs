using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;
    public static bool IsInstanciated
    {
        get { return instance != null; }
    }

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                MonoBehaviour[] instances = FindObjectsOfType<T>();

                if (instances.Length > 0)
                {
                    instance = (T)instances[0];
                }

                if (instances.Length > 1)
                {
                    return instance;
                }

                if (instance == null)
                {
                    return default;
                }
            }

            return instance;
        }
    }
}
