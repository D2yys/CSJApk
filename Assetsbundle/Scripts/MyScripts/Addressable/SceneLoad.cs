using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class SceneLoad : MonoBehaviour
{
    public string SceneName;
    public Text Test;
    public Scrollbar bar;


    public  void LoadScende()
    {
        Test.text = "场景加载中";
        StartCoroutine(LoadScene());

    }

    IEnumerator LoadScene()
    {

        var handle = Addressables.LoadSceneAsync(SceneName, UnityEngine.SceneManagement.LoadSceneMode.Additive, false);

        if (handle.Status == AsyncOperationStatus.Failed)
        {
            //加载失败
            Debug.LogError("场景加载异常：" + handle.OperationException.ToString());
            Test.text = ("场景加载失败，请检查网络后重启");
            yield break;

        }
        while (!handle.IsDone)
        {
            float bfb = handle.GetDownloadStatus().Percent * 90;
            int intbfb = (int)bfb;
            //Debug.Log("进度：" + bfb);
            Test.text ="加载中"+ intbfb.ToString() + "%";
            bar.size = handle.GetDownloadStatus().Percent*0.9f;
            yield return null;
        }
        bar.size = 0.9f;
        Test.text = ("场景加载完成");
                 
        handle.Result.ActivateAsync(); 

    }
}
