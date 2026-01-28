using HutongGames.PlayMaker.Actions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyNeiChun : MonoBehaviour
{
    public GameObject obj;

    //彻底在内存中销毁
    public void xiaohui()
    {

      DestroyImmediate(obj);

    }
}
