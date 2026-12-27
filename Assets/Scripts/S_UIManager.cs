using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class S_UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("UI")]
    [SerializeField] TMP_Text Credits;
    [SerializeField] TMP_Text Payouts;

    [SerializeField] GameObject betamount;
    [SerializeField] GameObject Howmuchdoyouwanttobet;

    [Header("UI Values")]
   
    [SerializeField] int credits = 1000;
   
    [SerializeField] int payouts = 0;
    [SerializeField] float timeinterval = 0.025f;
    int BetAmount = 100;

    [Header("Win Panel")]
    [SerializeField] RectTransform WinPanel;
    [SerializeField] private float WinpanelmoveY;
    [SerializeField] private float winpanelmovetime;



    [Header("Lose Panel")]
    [SerializeField] RectTransform LosePanel;
    [SerializeField] private float LosepanelmoveY;
    [SerializeField] private float losepanelmovetime;



    [Header("BettingPanel")]
    [SerializeField] private RectTransform BettingPanel;
    [SerializeField] private float BettingpanelmoveY;
    [SerializeField] private float BettingpanelDownY;
    [SerializeField] private float panelmovetime;
    [SerializeField] private GameObject[] BettingMulltiplier;
    private int payoutmultiplier = 1;

    [Header("vfx")]
    [SerializeField] private RectTransform[] Auraspheres;
    [SerializeField] private float rotationValue;
    [SerializeField] private float speed;
    bool iscredit = false;
    bool ispayout = false;
    bool isplaying = false;
    bool iscreditapplying = false;


    public static System.Action betamountset;
    public static System.Action SceneChange;


    private void OnEnable()
    {
        S_SlotMachineOutcome.credits += updatecredits;
        S_SlotMachineOutcome.payouts += updatepayouts;
    }

    private void OnDisable()
    {
        S_SlotMachineOutcome.credits -= updatecredits;
        S_SlotMachineOutcome.payouts -= updatepayouts;
    }

    void Start()
    {
        Credits.text = "Credits : " + credits;
        Payouts.text = "Payouts : " + payouts;
        panelup(); 
        AuraCircling();
    }


    //Bet Multipler
    public void BetMultiplier(int multiplier)
    {
       payoutmultiplier = multiplier;

        BetAmount = 100;
        BetAmount = BetAmount *  multiplier;
        betamountset?.Invoke();
        S_AudioManager.instance.playbuttonSound();
        panelDown();
    }

    private void updatecredits(bool isjackpot)
    {
      
        StartCoroutine(startupdatecredits(isjackpot));

     
    }

    IEnumerator startupdatecredits(bool isjackpot)
    {
        iscredit = true;
        CheckCreditMoney();


        for (int i = 1; i <= BetAmount; i++)
        {
           
            credits -= 1;
            credits = Mathf.Max(0, credits);
            Credits.text = "Credits : " + Mathf.Max(0 , credits);
            yield return new WaitForSeconds(timeinterval);
        }
        yield return new WaitForSeconds(1f);
        iscredit = false;
        CheckCreditMoney();
       

        if (credits <= 0 && !isjackpot)
        {
            losecondition();
        }
        else if(credits >= 7000 )
        {
            Wincondition();
        }  
    }

    private void updatepayouts(bool isjackpot , int pay)
    {

        if (isjackpot)
        {

           StartCoroutine(startupdatepayouts(pay));
           
        }
        else
        {
            payouts += pay;
            Payouts.text = "payouts : " + payouts;
            
            
        }
       
      
    }

    IEnumerator startupdatepayouts(int pay)
    {
      
        ispayout = true;
        pay = pay * payoutmultiplier;
        CheckCreditMoney();
        for (int i = 1; i <= pay; i++)
        {
            payouts += 1;
            payouts = Mathf.Max(0, payouts);
            Payouts.text = "Payouts : " + Mathf.Max(0, payouts); 
            yield return new WaitForSeconds(timeinterval);
        }
        pay = 0;
        yield return new WaitForSeconds(1f);
        iscredit = true;
        CheckCreditMoney();
        int transferamount = payouts;

        for (int i = 1; i <= transferamount; i++)
        {

            credits++;
            credits = Mathf.Max(0 , credits);
            payouts--;
            payouts = Mathf.Max(0,payouts);
            Credits.text = "Credits : " + Mathf.Max(0 , credits);
            Debug.Log(credits);
            Payouts.text = "Payouts : " + Mathf.Max(0, payouts);
            yield return new WaitForSeconds(timeinterval);
        }
        yield return new WaitForSeconds(0.5f);
        ispayout = false;
        iscredit = false;
        if (credits >= 7000) Wincondition();
        CheckCreditMoney();
       
    }

    public void yesButton()
    {
        StartCoroutine(bettingbuttonAnimation());
    }

    IEnumerator bettingbuttonAnimation()
    {
        betamount.SetActive(false);
        Howmuchdoyouwanttobet.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        BettingMulltiplier[0].SetActive(true);
        yield return new WaitForSeconds(0.2f);
        BettingMulltiplier[1].SetActive(true);
        yield return new WaitForSeconds(0.2f);
        BettingMulltiplier[2].SetActive(true);
    }

    private void panelup()
    {
        BettingPanel.DOKill();
       // Debug.Log("did it work");
        BettingPanel.DOAnchorPosY(BettingpanelmoveY, panelmovetime).SetEase(Ease.InOutSine);
    }
    private void panelDown()
    {
        BettingPanel.DOKill();
        BettingPanel.DOAnchorPosY(BettingpanelDownY, panelmovetime).SetEase(Ease.Linear).OnComplete(() =>
            {
                Howmuchdoyouwanttobet.SetActive(false);
                foreach(GameObject mulitplier in BettingMulltiplier)
                {
                    mulitplier.SetActive(false);
                }
                betamount.SetActive(true);
            });
    }


    private void CheckCreditMoney()
    {
        isplaying = iscredit  || ispayout;
     

        if(isplaying == iscreditapplying)
        {
            return;
        }

        iscreditapplying = isplaying;

       if (isplaying)
        {
            S_AudioManager.instance.playCreditsSound();
        }
       else
        {
            S_AudioManager.instance.stopCreditsSound();
            panelup();
        }
    }
   


    private void Wincondition()
    {
        WinPanel.DOAnchorPosY(WinpanelmoveY, losepanelmovetime).SetEase(Ease.InOutSine);
      


    }

    private void losecondition()
    {
        LosePanel.DOAnchorPosY(WinpanelmoveY, losepanelmovetime).SetEase(Ease.InOutSine);
     

    }

    public void SceneChangeButton()
    {
        SceneChange?.Invoke();
    }

    private void AuraCircling()
    {
        Auraspheres[0].DORotate( new Vector3(0,0,rotationValue), 2f).SetLoops(  -1,loopType:LoopType.Yoyo).SetEase(Ease.InOutSine);
        Auraspheres[1].DORotate( new Vector3(0,0,-rotationValue), 2f).SetLoops(  -1,loopType:LoopType.Yoyo).SetEase(Ease.InOutSine);

    }

  

}
