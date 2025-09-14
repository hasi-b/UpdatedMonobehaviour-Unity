using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using  Gr13f;

namespace Gr13f
{
    

public class UpdatedManager : MonoBehaviour
{
     public static UpdatedManager Instance { get; private set; }
    public static List<IObserver> ObserverList = new List<IObserver>();
    public static List <IObserver> PendingObserver = new List<IObserver>();
    static int currentIndex;
    public static void RegisterList(IObserver observerScript)
    {
        PendingObserver.Add(observerScript);
    }
    public static void DeRegisterList(IObserver observerScript)
    {
        ObserverList.Remove(observerScript);
        currentIndex--;
    }

     [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void InitializeOnLoad()
        {
            if (Instance == null)
            {
                var go = new GameObject("UpdatedManager");
                Instance = go.AddComponent<UpdatedManager>();
                UnityEngine.Object.DontDestroyOnLoad(go);
            }
        }

    private void Update()
    {
        for (currentIndex = ObserverList.Count-1; currentIndex>=0;currentIndex--)
        {
            ObserverList[currentIndex].UpdatedObservedLoop();
        }
        ObserverList.AddRange(PendingObserver);
        PendingObserver.Clear();
    }
}
}
