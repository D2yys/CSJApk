using HutongGames.PlayMaker;

using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
#if UNITY_WEBGL
using WeChatWASM;
using Random = System.Random;

public class WxInit : MonoBehaviour
{

    public string[] Title;
    public string[] textureUrl;

    public WXBannerAd BannerAd;
    public WXRewardedVideoAd RewardedVideoAd;
   
    public WXCustomAd DialogAd;
    public WXCustomAd RightIconAd;
    public WXInterstitialAd IntersAd;
    public WXCustomAd LeftIconAd;
    public WXCustomAd Right3Ad;
    public WXCustomAd LeftAd;
    public PlayMakerFSM Fsm;
    public WXCustomAd ZDEGeZi;
    public Texture Hade;
    bool WebGl = true;
    public int ChaPingLevel = 1;
    //左侧3格子
    public int Zuo3Top;
    public int Zuo3Left;
    //右3格子
    public int You3Top;
    public int You3Left;
    //弹窗格子坐标
    public int GeZiDialogTop;
    public int GeZiDialogleft;
    //格子广告的宽度
    public int GeziWidth;
    //左下格子
    public int ZuoGeZiTop;
    public int ZuoGeZiLeft;
    //右下格子
    public int YouGeZiTop;
    public int YouGeziLeft;


    //Banner坐标   
    public int BannerTop;
    public int BannerLeft;
    public int BannerWidth;
    public int Bannerheight;  

    public int ChangJingZhi;

    private string VideoId = "adunit-506404dc9f73612a";
    private string IntersAdId = "adunit-d8e65a1aca17b2d0";
    private string BannerId = "adunit-9b18287d5247f6da";
    private string DialogId = "adunit-42818d5b237aec27";
    private string left3Id = "adunit-8c4e6d4214362732";
    private string Right3Id = "adunit-373e21cd68bac518";
    private string LeftIconId = "adunit-26594289104beaaa";
    private string RightIconId = "adunit-9ece8e0555f596a7";


    private static WXGameClubButton clubBtn;  
    private bool LogInEnd;    //登录过将不再登录

    private void Start()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            WebGl = true;
        }
        else
        {
            WebGl = false;

        }
    }


        //初始化微信用户头像，和名字
        public void InitWxUser()
    {

        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            WebGl = true;
            InitSDK();
        }
        else
        {
            WebGl = false;
            PlayMakerFSM.BroadcastEvent("Level2InLobby");
        }
    }

    private void InitSDK()
    {

        WX.InitSDK((code) =>
        {
            //TuiJian();
            var sss = WX.GetLaunchOptionsSync(); //获得用户登录的场景值
            ChangJingZhi = (int)sss.scene;
            CreateBannerAd();
            CreateIntersAd();
            CreateRewardedVideoAd();
            CreateDownDialog();
            CreateLeftIcon();
            CreateRigtIcon();
            CreateLeft3();
            CreateRight3();
            GetHide(); //url获取头像
        });

    }



    // 底部banner广告示例
    private void CreateBannerAd()
    {


        var sysInfo = WX.GetSystemInfoSync();

        BannerAd = WX.CreateBannerAd(new WXCreateBannerAdParam()
        {

            adUnitId = BannerId,
            adIntervals = 300,

            style = new Style()
            {

                left = (int)(sysInfo.windowWidth - BannerWidth) / 2,

                top = BannerTop,

                width = BannerWidth,

                height = Bannerheight,
            }
        });

        BannerAd.OnError((WXADErrorResponse res) =>
                 {

                 });

        BannerAd.OnLoad((res) =>
        {

        });
        BannerAd.OnResize((WXADResizeResponse res) =>
             {
                 BannerAd.style.top = (int)sysInfo.windowHeight - BannerAd.style.realHeight - 1;
             });

    }
    public void ShowBannerAd()
    {
        if (WebGl == true)
            BannerAd.Show();

    }


    public void HideBannerAd()

    {
        if (WebGl == true)
            BannerAd.Hide();

    }

    //奖励视频
    private void CreateRewardedVideoAd()
    {
        RewardedVideoAd = WX.CreateRewardedVideoAd(new WXCreateRewardedVideoAdParam()
        {
            adUnitId = VideoId,
        });
        RewardedVideoAd.OnLoad((res) =>
        {
            PlayMakerFSM.BroadcastEvent("Level2InLobby");
            //Debug.Log("RewardedVideoAd.OnLoad:" + JsonUtility.ToJson(res));
            var reportShareBehaviorRes = RewardedVideoAd.ReportShareBehavior(new RequestAdReportShareBehaviorParam()
            {
                operation = 1,
                currentShow = 1,
                strategy = 0,
                shareValue = res.shareValue,
                rewardValue = res.rewardValue,
                depositAmount = 100,
            });
           
        });
        RewardedVideoAd.OnError((err) =>
        {
           
        });
        RewardedVideoAd.OnClose((res) =>
        {
            

            if ((res != null && res.isEnded) || res == null)
            {
                
                var numLives = FsmVariables.GlobalVariables.GetFsmGameObject("Manager");
                GameObject Manager = numLives.Value;

                Manager.GetComponents<PlayMakerFSM>().First(fsm => fsm.Fsm.Name == "Shop").SendEvent("AdGet");
            }
            else
            {
                // 播放中途退出，不下发游戏奖励
                var numLives = FsmVariables.GlobalVariables.GetFsmGameObject("Manager");
                GameObject Manager = numLives.Value;

                Manager.GetComponents<PlayMakerFSM>().First(fsm => fsm.Fsm.Name == "Shop").SendEvent("AdGetError");
            }


        });
        RewardedVideoAd.Load();
    }

    public void ShowRewardedVideoAd()
    {

        string myid =  FsmVariables.GlobalVariables.GetFsmString("Data_myOpenId").Value;

        if (WebGl == true && myid!= "o-ymr4n03VTpodhQsrmuS3dyaiUA")
        {
            RewardedVideoAd.Show();
        }
        else
        {
            var numLives = FsmVariables.GlobalVariables.GetFsmGameObject("Manager");
            GameObject Manager = numLives.Value;

            Manager.GetComponents<PlayMakerFSM>().First(fsm => fsm.Fsm.Name == "Shop").SendEvent("AdGet");
        }



    }

    //插屏广告
    private void CreateIntersAd()
    {
        IntersAd = WX.CreateInterstitialAd(new WXCreateInterstitialAdParam()
        {
            adUnitId = IntersAdId,

        });
        IntersAd.OnLoad((res) =>
        {
           // IntersAd.Show();
        });

    }

    public void ShowIntersAd()
    {
       
        if (WebGl == true)
        {
           IntersAd.Show();

        }
    }
 


    //弹窗下面的广告
    private void CreateDownDialog()
    {
        var sysInfo = WX.GetSystemInfoSync();

        DialogAd = WX.CreateCustomAd(new WXCreateCustomAdParam()
        {
            adUnitId = DialogId,
            adIntervals = 120,
            style = {

                left =((int)sysInfo.windowWidth-GeziWidth)/2+ GeZiDialogleft,
                top = GeZiDialogTop,
            },
        });

    }

    public void ShowDialogAd()
    {
        if (WebGl == true)
        {
            DialogAd.Show();
        }

    }
    public void HideDialogAd()
    {
        if (WebGl == true)
        {
            DialogAd.Hide();
        }

    }

    // 左单格子
    private void CreateLeftIcon()
    {
        var sysInfo = WX.GetSystemInfoSync();
        LeftIconAd = WX.CreateCustomAd(new WXCreateCustomAdParam()
        {
            adUnitId = LeftIconId,
            adIntervals = 120,
            style = {
                left = ZuoGeZiLeft,
                top = ZuoGeZiTop,
            },
        });

    }

    public void LeftIconShow()
    {
        if (WebGl == true)
        {
            LeftIconAd.Show();
        }

    }
    public void LeftIconHide()
    {
        if (WebGl == true)
        {
            LeftIconAd.Hide();
        }

    }


    // 右单格子
    private void CreateRigtIcon()
    {
        var sysInfo = WX.GetSystemInfoSync();

        RightIconAd = WX.CreateCustomAd(new WXCreateCustomAdParam()
        {
            adUnitId = RightIconId,
            adIntervals = 180,
            style = {
                left =(int)sysInfo.windowWidth+ YouGeziLeft,
                top = YouGeZiTop
            },
        });
        //RightIconAd.OnLoad((res) =>
        //{

        //});

    }
    public void RitIconShow()
    {
        if (WebGl == true)
        {
            RightIconAd.Show();

        }
    }
    public void RightIconHid()
    {
        if (WebGl == true)
        {
            RightIconAd.Hide();
        }
    }


    //左3个格子
    private void CreateLeft3()
    {
        var sysInfo = WX.GetSystemInfoSync();
         LeftAd= WX.CreateCustomAd(new WXCreateCustomAdParam()
        {
            adUnitId = left3Id,
            adIntervals = 120,
            style = {
                left = Zuo3Left,
                top = Zuo3Top,
            },
        });

    }
    //右3格子
    private void CreateRight3()
    {
        var sysInfo = WX.GetSystemInfoSync();
        Right3Ad = WX.CreateCustomAd(new WXCreateCustomAdParam()
        {
            adUnitId = Right3Id,
            adIntervals = 120,
            style = {

                left = (int)sysInfo.windowWidth+You3Left,
                top = You3Top,
            },
        });
    }
    public void Right3Show()
    {
        if (WebGl == true)
        {
            Right3Ad.Show();
            LeftAd.Show();
        }
        else
        {
            PlayMakerFSM.BroadcastEvent("AdZuoYouGeZiShow");
        }
    }
    public void Right3Hid()
    {
        if (WebGl == true)
        {
            Right3Ad.Hide();
            LeftAd.Hide();
        }
        else
        {
            PlayMakerFSM.BroadcastEvent("AdZuoYouGeZiHide");
        }
    }


    //创建游戏圈按钮
    public void Quan(Transform tra, Camera camera = null)
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
             CreateClubBtn(tra, camera);
        }


    }

    //创建游戏圈按钮
    public static void CreateClubBtn(Transform tra, Camera camera = null)
    {

        if (camera == null)
        {
            camera = Camera.main;
        }

        WeChatWASM.SystemInfo systemInfo = WX.GetSystemInfoSync(); ;
        float ux = Screen.width;
        float uy = Screen.height;
        float wx = (float)systemInfo.screenWidth;
        float wy = (float)systemInfo.screenHeight;
        float sx = wx / ux;
        float sy = wy / uy;

        Vector3 screenPoint = RectTransformUtility.WorldToScreenPoint(camera, tra.position);
        //Rect r = Utility.UGUI.GetSize(tra.gameObject);
        float bw = 350 * sx;   //宽
        float bh = 100 * sy; //高
        float bx = screenPoint.x * sx - bw * 0.5f;
        float by = (Screen.height - screenPoint.y) * sy - bh * 0.5f;

        Debug.Log($"CreateClubBtn++++ux:{ux} uy:{uy} wx:{wx} wy:{wy} sx:{sx} sy:{sy} bw:{bw} bh:{bh} bx:{bx} by:{by} screenX:{screenPoint.x} screenY:{screenPoint.y}");
        CreateClubBtn(new Rect(bx, by, bw, bh));


    }

    public static void CreateClubBtn(Rect rect)
    {

        if (clubBtn != null)
        {
            return;
        }
        clubBtn = WX.CreateGameClubButton(new WXCreateGameClubButtonParam()
        {
            text = "",
            style = new GameClubButtonStyle()
            {
                left = (int)rect.x,
                top = (int)rect.y,
                width = (int)rect.width,
                height = (int)rect.height,
            }
        });
        clubBtn.Show();

    }
    public void hideeClubBtn()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
             clubBtn.Hide();
        }
    }
    //显示游戏圈按钮
    public void showClubBtn()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
             clubBtn.Show();
        }
    }
    //根据Url获取头像图片 
    public void GetHide()
    {
        string hideurl = FsmVariables.GlobalVariables.GetFsmString("Data_Url").Value;

        if(hideurl.Length>10)
        StartCoroutine(LoadAvatar(FsmVariables.GlobalVariables.GetFsmString("Data_Url").Value));//头像显示

         
    }



    public void GetUserInfo() //获得用户数据
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer && LogInEnd == false)
        {
            LoginOption loginOption = new LoginOption()
            {
                success = LoginSuccess,
                fail = (result) => { Debug.Log($"登录失败 code={result.errno} msg={result.errMsg}"); }
            };

            WX.Login(loginOption);
        }
        else
        {
            Fsm.SendEvent("弹窗");
        }
    }

    /// <summary>
    /// 登陆成功回调
    /// </summary>
    /// <param name="result"></param>
    private void LoginSuccess(LoginSuccessCallbackResult result)
    {
        //PlayMakerFSM.BroadcastEvent("Level2InLobby");

        var code = result.code;

        GetSettingOption getSettingOption = new GetSettingOption()
        {
            success = GetSettingSuccess,
            // fail = (result) => { Debug.Log($"获取设置信息失败 {result.errMsg}"); }
        };
        WX.GetSetting(getSettingOption);
    }



    /// <summary>
    /// 获取玩家配置成功
    /// </summary>
    /// <param name="result"></param>
    private void GetSettingSuccess(GetSettingSuccessCallbackResult result)
    {
        if (!result.authSetting.ContainsKey("scope.userInfo") || !result.authSetting["scope.userInfo"])
        {
            Debug.Log("生成按钮开始请求获取用户信息");

            //此处设置虚拟按钮大小 
            WXUserInfoButton wxUserInfoButton = WX.CreateUserInfoButton(0, 0, Screen.width, Screen.height, "zh_CN", false);
            wxUserInfoButton.Show();
            wxUserInfoButton.OnTap((data) =>
            {
                if (data.errCode == 0)
                {

                    Debug.Log(name);
                    FsmVariables.GlobalVariables.GetFsmString("Data_name").Value = data.userInfo.nickName;
                    FsmVariables.GlobalVariables.GetFsmString("Data_Url").Value = data.userInfo.avatarUrl;
                    StartCoroutine(LoadAvatar(data.userInfo.avatarUrl));//头像显示

                    wxUserInfoButton.Hide();

                }
                else
                {
                    Fsm.SendEvent("未同意授权");
                    wxUserInfoButton.Hide();


                }
            });
        }
        else//  Debug.Log("已获取过权限");
        {
            GetUserInfoOption getUserInfoOption = new GetUserInfoOption()
            {
                lang = "zh_CN",
                withCredentials = false,
                success = GetUserInfoSuccess,
                fail = (result) =>
                {
                    Debug.Log($"获取玩家信息失败 {result.errMsg}");
                }
            };
            WX.GetUserInfo(getUserInfoOption);

            LogInEnd = true;

        }
    }



    /// <summary>
    /// 获取玩家信息成功回调
    /// </summary>
    /// <param name="data"></param>
    private void GetUserInfoSuccess(GetUserInfoSuccessCallbackResult data)
    {
        FsmVariables.GlobalVariables.GetFsmString("Data_Url").Value = data.userInfo.avatarUrl;
        FsmVariables.GlobalVariables.GetFsmString("Data_name").Value = data.userInfo.nickName;
        StartCoroutine(LoadAvatar(data.userInfo.avatarUrl));

    }



    IEnumerator LoadAvatar(string url)
    {
        // 加载头像图片
        UnityWebRequest uwr = UnityWebRequestTexture.GetTexture(url);

        yield return uwr.SendWebRequest(); // 等待请求完成

        if (uwr.result != UnityWebRequest.Result.Success)
        {
            //Debug.Log("加载Url图片失败地址是" + url);  

        }
        else
        {
            Hade = DownloadHandlerTexture.GetContent(uwr);
        }
        Fsm.SendEvent("弹窗");
    }


    //分享
    public void OnShareClick()
    {
        Random random = new Random();

        int randIndex = random.Next(Title.Length); //获得随机的表id用来索引标题和图片    

        WX.ShareAppMessage(new ShareAppMessageOption()//   这里的imageUrl尺寸长宽比例是5:4
        {
            title = Title[randIndex],
            imageUrl = textureUrl[randIndex],
        }); ;
    }

    //客服唤醒
    public void KeFu()
    {

        WX.OpenCustomerServiceConversation(new OpenCustomerServiceConversationOption() 
        { 
                        
        });
        
    }

    //推荐唤醒
    public void TuiJian()
    {
        var pageManager = WX.CreatePageManager();


        pageManager.Show(new ShowOption() 
        
        { 
            openlink = "TWFRCqV5WeM2AkMXhKwJ03MhfPOieJfAsvXKUbWvQFQtLyyA5etMPabBehga950uzfZcH3Vi3QeEh41xRGEVFw",
        
        
        });

    }

}
#endif