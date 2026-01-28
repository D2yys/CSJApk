using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class GameObjetLoad : MonoBehaviour
{
    public bool Addressable;
    public GameObject Obj;
    public PlayMakerFSM Fsm;

    public void GameObj(string key)
    {
        if (Addressable == true)
        {

            Addressables.LoadAssetAsync<GameObject>(key).Completed += (hal) =>
            {


                Obj = hal.Result;

                Fsm.SendEvent("GetOK");

               // Addressables.Release(hal);

            };

        }
        else
        {
            Obj = Resources.Load("Triple/Icon/" + key + "", typeof(GameObject)) as GameObject;

            Fsm.SendEvent("GetOK");
        }
    }
}
