using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Newtonsoft.Json.Linq;
using Demo;
using UnityEngine.Networking;
using HutongGames.PlayMaker;

public class ScrollIndexCallback1 : MonoBehaviour 
{
    public RawImage image;
    public Text id;
    public Text Pname;
    public Text leveltext;
     string url;
    JObject jsonData;
    string dataname;
    public Texture t;


    void ScrollCellIndex(int idx )
    {
        id.text = (idx+1).ToString();
        Animator a   = GetComponent<Animator>();
        Image b = GetComponent<Image>();
        switch (idx)
        {
            case 0:
                a.Play("1");           
                break;
            case 1:
                a.Play("2");
                break;
            case 2:
                a.Play("3");
                break;
        }
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            InitOnStart Instart = FindObjectOfType<InitOnStart>();
            jsonData = Instart.MyjsonData;
             dataname = ((string)jsonData["data"][idx]["gamedata"]["name"]).Replace("string", string.Empty).Replace("(", string.Empty).Replace(")", string.Empty);
            leveltext.text = "第" + ((string)jsonData["data"][idx]["gamedata"]["level"]).Replace("int", string.Empty).Replace("(", string.Empty).Replace(")", string.Empty) + "关";
            url = ((string)jsonData["data"][idx]["gamedata"]["Data_HaidUrl"]).Replace("string", string.Empty).Replace("(", string.Empty).Replace(")", string.Empty);
         
        }
        

        if (Pname != null)
        {
            Pname.text = dataname;
        }
        if (image != null)
        {
            image.texture = t;
            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                if (url.Length > 10)
                    StartCoroutine(LoadImages());
            }
         
        }
        gameObject.name = idx.ToString();
    }
    IEnumerator LoadImages()
    {

        UnityWebRequest uwr = UnityWebRequestTexture.GetTexture(url);
        yield return uwr.SendWebRequest(); 

        if (uwr.result != UnityWebRequest.Result.Success)
        {                      
        }
        else
        {
            Texture2D texture = DownloadHandlerTexture.GetContent(uwr);
            image.texture = texture;          
        }
    }

}
