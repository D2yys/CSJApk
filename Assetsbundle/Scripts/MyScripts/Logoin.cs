using Passport;
using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Unity.Passport.Runtime;
using Unity.Passport.Runtime.UI;
using Unity.Passport.Sample.Scripts.Leaderboard;
using Unity.UOS.Auth;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Login : MonoBehaviour
{

    [Header("排行榜面板")] public GameObject leaderboardPanel;
    private LeaderboardUIController _leaderboardUIController;
    [Tooltip("头像")] public Image userAvatar;
    //[Tooltip("账号名")] public TextMeshProUGUI userId;
    [Tooltip("默认头像")] public Sprite defaultAvatar;
    [Tooltip("当前选中的服务器")] public Text currentRealmText;
    [Tooltip("角色信息")] public Text personaName;
    [Tooltip("角色ID")] public Text personaID;
    [Tooltip("Fsm")] public PlayMakerFSM Fsm;

    private Persona _currentPersona;


    public string userame;

    private string _currentRealm; // 当前选中的域


    public string UID;   //本地生成唯一登录ID，清除本地数据后无法恢复



    
    public void CreatUserId()   //生成登录账号用的唯一id
    {
        UID = Guid.NewGuid().ToString();

        Debug.Log("生成的唯一id是" + UID);
        Fsm.SendEvent("ID生成");
    }


   

    //登录
    public async void UOSLogIn()
    {

        _leaderboardUIController = leaderboardPanel.GetComponent<LeaderboardUIController>();

        await PassportFeatureSDK.Initialize();
       
        await AuthTokenManager.ExternalLogin(UID, null, "玩家");     
        
        _callback(PassportEvent.Completed);



    }

    //测试方法
    public async void Test() 
    {
        _leaderboardUIController = leaderboardPanel.GetComponent<LeaderboardUIController>();
        await PassportFeatureSDK.Initialize();
        GetRealm();
    }
 

    private async void _callback(PassportEvent passportEvent)
    {
        switch (passportEvent)
        {

            case PassportEvent.Completed:
                Debug.Log("登录成功");
                //await GetPlayerInfo();   //获取玩家数据
                GetRealm();    //登录服务器               
                break;
        }
    }


    //玩家信息
    private async Task GetPlayerInfo()
    {
        var userInfo = await PassportSDK.Identity.GetUserProfileInfo();
        //userId.text = $"{userInfo.Name}";

        if (userInfo.AvatarUrl != "")
        {
            StartCoroutine(DownSprite(userInfo.AvatarUrl));
        }
        else
        {
            userAvatar.sprite = defaultAvatar;
        }
    }

    /// <summary>
    /// 获取该应用下的域
    /// </summary>
    private async void GetRealm()
    {

        try
        {
            var list = await PassportSDK.Identity.GetRealms();


            if (!list.Any())//服务器数量空 bug 跳出
            {
                UIMessage.Show("请到网站上进行域配置(Passport -> 域管理)", MessageType.Error);
                return;
            }

            _currentRealm = list[0].RealmID;
            currentRealmText.text = list[0].Name;
            StartGame();

        }
        catch (PassportException e)
        {
            Debug.Log(e.Code);
        }
    }


    /// <summary>
    /// 开始游戏，选中角色，如果没有角色则展示新建角色面板
    /// </summary>
    public async void StartGame()
    {
        var persona = await PassportSDK.Identity.GetPersonaByRealm(_currentRealm);

        if (persona != null)
        {
            await OnSelectPersona(persona);

            await _leaderboardUIController.Init();    //初始排行榜
            Fsm.SendEvent("登录完成");
        }
        else
        {
            // 展示创建新角色面板            
        }
    }

    /// <summary>
    /// 选择某个角色
    /// </summary>
    /// <param name="persona"></param>
    private async Task OnSelectPersona(Persona persona)
    {
        try
        {
            _currentPersona = persona;
            await PassportSDK.Identity.SelectPersona(persona.PersonaID);
            personaName.text = $"{persona.DisplayName}";
            personaID.text = $"角色 ID：{persona.PersonaID}";
        }
        catch (PassportException e)
        {
            Debug.Log(e.Code);
        }
    }

    IEnumerator DownSprite(string url)
    {
        // 协议替换
        url = url.Replace("http://", "https://");
        UnityWebRequest wr = new UnityWebRequest(url);
        DownloadHandlerTexture texD1 = new DownloadHandlerTexture(true);
        wr.downloadHandler = texD1;

        yield return wr.SendWebRequest();

        if (wr.error == null)
        {
            var width = texD1.texture.width;
            var height = texD1.texture.height;
            Texture2D tex = texD1.texture;

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            userAvatar.sprite = sprite;
        }
    }

    public void GaiName() //修改角色名字
    {

        Gaiming();

    }
    private async void Gaiming()
    {
        try
        {
            await PassportSDK.Identity.UpdatePersona(userame);
            await PassportSDK.Identity.UpdateUserProfileInfo(userame);
        }

        catch (PassportException e)
        {
            Debug.Log(e.Code);

            string log = e.ErrorMessage;

            bool ybool = log.Contains("无效的名字");
            if (ybool == true)
            {
                Debug.Log("名字无效!!!!请重新输入");

            }
        }
    }
  
}