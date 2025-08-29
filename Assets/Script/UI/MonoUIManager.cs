using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonoUIManager : MonoBehaviour
{
    public void Awake()
    {
        UIManager.Instance.InsertUIManager(gameObject.name, this);
    }
}
