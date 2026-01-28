using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class TextureLoad : MonoBehaviour
{
    public bool Addressable;   
    public Texture Icon;
    public PlayMakerFSM Fsm;

    public void GetTexture(string iconkey)
    {
        if (Addressable == true)
        {

            Addressables.LoadAssetAsync<Texture>(iconkey).Completed += (hal) =>
            {


                Icon = hal.Result;

                Fsm.SendEvent("GetOK");
              
         
                
            };

        }
        else
        {
            Icon = Resources.Load("Triple/Icon/" + iconkey + "", typeof(Texture)) as Texture;
            
            Fsm.SendEvent("GetOK");
        }
    }
}
