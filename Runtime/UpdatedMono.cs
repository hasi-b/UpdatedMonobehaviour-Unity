using Gr13f;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Gr13f
{
public class UpdatedMono : MonoBehaviour, IObserver
{


    protected virtual void OnEnable()
    {
        UpdatedManager.RegisterList(this);  
    }

    protected virtual void OnDisable()
    {
        UpdatedManager.DeRegisterList(this);
    }

    public virtual void UpdatedObservedLoop()
    {
        
    }
}
}
