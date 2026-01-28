//    (c) Jean Fabre, 2011-2015 All rights reserved.
//    http://www.fabrejean.net

// INSTRUCTIONS
// Drop a PlayMakerHashTableProxy script onto a GameObject, and define a unique name for reference if several PlayMakerHashTableProxy coexists on that GameObject.
// In this Action interface, link that GameObject in "hashTableObject" and input the reference name if defined. 
// Note: You can directly reference that GameObject or store it in an Fsm variable or global Fsm variable

using UnityEngine;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace HutongGames.PlayMaker.Actions
{
    [ActionCategory("Easy Save 2")]
    [Tooltip("Loads a PlayMaker HashTable Proxy component using EasySave")]
    public class HashTableEasyLoad : HashTableActions
    {

        [ActionSection("Set up")]

        [RequiredField]
        [Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
        [CheckForComponent(typeof(PlayMakerHashTableProxy))]
        public FsmOwnerDefault gameObject;

        [Tooltip("Author defined Reference of the PlayMaker HashTable Proxy component ( necessary if several component coexists on the same GameObject")]
        [UIHint(UIHint.FsmString)]
        public FsmString reference;

        [ActionSection("Easy Save Set Up")]

        [Tooltip("A unique tag for this save. For example, the object's name if no other objects use the same name. Leave to none or empty, to use the GameObject Name + Fsm Name + array Reference as tag.")]
        public FsmString uniqueTag = "";

        [RequiredField]
        [Tooltip("The name of the file that we'll create to store our data.")]
        public FsmString saveFile = "defaultES2File.txt";

        [Tooltip("Whether the data we are loading is stored in the Resources folder.")]
        public FsmBool loadFromResources;


        public FsmEvent JsonNull;
        public FsmEvent End;     //注意等待回调的脚本不能用默认Finish动作  ，代码执行完成未回调成功会直接跳过
        public FsmBool cloud;   //不勾选就是本地数据加载，勾选是云数据加载

        public FsmString Ip;

        string json = "null";

        public class ReqData
        {
            public int coin;
            public int tili;

        }
        public override void Reset()
        {
            gameObject = null;
            reference = null;
            JsonNull = null;
            End = null;

            uniqueTag = new FsmString() { UseVariable = true };

            saveFile = "defaultES2File.txt";

            loadFromResources = false;
            cloud = false;
        }

        public override void OnEnter()
        {

            if (SetUpHashTableProxyPointer(Fsm.GetOwnerDefaultTarget(gameObject), reference.Value))
                LoadHashTable();

            Finish();
        }


        public void LoadHashTable()
        {
            if (!isProxyValid())
                return;

            string _tag = uniqueTag.Value;

            if (string.IsNullOrEmpty(_tag))
            {
                _tag = Fsm.GameObjectName + "/" + Fsm.Name + "/hashTable/" + reference;
            }

            ES2Settings loadSettings = new ES2Settings();

            if (loadFromResources.Value)
            {
                loadSettings.saveLocation = ES2Settings.SaveLocation.Resources;
            }

            //本地数据加载
          

                Dictionary<string, string> _dict = ES2.LoadDictionary<string, string>(saveFile.Value + "?tag=" + _tag);

                string json = JsonConvert.SerializeObject(_dict);

                //Debug.Log("加载的数据是："+json);
                proxy.hashTable.Clear();

                foreach (string key in _dict.Keys)
                {
                    // Debug.Log(_dict[key]);
                    proxy.hashTable[key] = PlayMakerUtils.ParseValueFromString(_dict[key]);
                }

                Fsm.Event(End);
            

        }


        void LoadEnd()
        {


            if (json == "null" || json.Length <= 0)
            {


                Fsm.Event(JsonNull);// 取值空事件

                return;
            }



            Dictionary<string, string> _dict_new = new Dictionary<string, string>();
            _dict_new = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);



            proxy.hashTable.Clear();


            foreach (string key in _dict_new.Keys)
            {
                //Debug.Log(_dict_new[key]);
                proxy.hashTable[key] = PlayMakerUtils.ParseValueFromString(_dict_new[key]);
            }

            Fsm.Event(End);
            Debug.Log("有数据数据赋值到脚本");

        }


       
    }
}



