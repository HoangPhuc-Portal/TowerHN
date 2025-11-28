using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    public static T Instance
    {

        get
        {
            if( _instance == null)
            {
                _instance = FindObjectOfType<T>();
            }
            return _instance;
        }
    }
    protected virtual void Awake()
    {
        // n?u _instance chua ton tai -> thi gan this vao _instance
        if ( _instance == null )
        {
            _instance = this as T;
            DontDestroyOnLoad(gameObject);
        }
        /*
        If _instance already exists and the current
        object is not the primary instance ? destroy it.
        */
        //else if (_instance != this)
        //{
        //    Destroy(gameObject);
        //}
    }
}
