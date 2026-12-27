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
    [SerializeField] int credits = 500;
    [SerializeField] int payouts = 0;
    [SerializeField] float timeinterval = 0.025f;
    int BetAmount = 100;

    [Header("BettingPanel")]
    [SerializeField] private RectTransform BettingPanel;
    [SerializeField] private float BettingpanelmoveY;
    [SerializeField] private float BettingpanelDownY;
    [SerializeField] private float panelmovetime;
    [SerializeField] private GameObject[] BettingMulltiplier;

    [Header("vfx")]
    [SerializeField] private RectTransform[] Auraspheres;
    [SerializeField] private float rotationValue;
    [SerializeField] private float speed;
    bool iscredit = false;
    bool ispayout = false;
 

    public static System.Action betamountset;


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
        AuraCircling();
    }

    public void BetMultiplier(int multiplier)
    {
        BetAmount *= multiplier;
        betamountset?.Invoke();
        S_AudioManager.instance.playbuttonSound();
        panelDown();
    }

    private void updatecredits()
    {
      
        StartCoroutine(startupdatecredits());

     
    }

    IEnumerator startupdatecredits()
    {
        iscredit = true;
       
        for (int i = 1; i <= BetAmount; i++)
        {
           
            credits -= 1;
            Credits.text = "Credits : " + credits;
            yield return new WaitForSeconds(timeinterval);
        }
        yield return new WaitForSeconds(1f);
        iscredit = false;

        if(credits <= 0)
        {
            losecondition();
        }
        else if(credits >= 10000)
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
        for (int i = 1; i <= pay; i++)
        {
            payouts += 1;
            Payouts.text = "Payouts : " + payouts;
            yield return new WaitForSeconds(timeinterval);
        }
        yield return new WaitForSeconds(1f);
        iscredit = true;

        for (int i = 1; i <= payouts; i++)
        {

            credits += 1;
            payouts -= 1;
            Credits.text = "Credits : " + credits;
            Payouts.text = "Payouts : " + payouts;
            yield return new WaitForSeconds(timeinterval);
        }
        yield return new WaitForSeconds(0.5f);
        ispayout = false;
        iscredit = false;
        panelup();
    }

    public void yesButton()
    {
        StartCoroutine(bettingbuttonAnimation());
    }

    IEnumerator bettingbuttonAnimation()
    {
        betamount.SetActive(false);
        Howmuchdoyouwanttobet.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        BettingMulltiplier[0].SetActive(true);
        yield return new WaitForSeconds(0.5f);
        BettingMulltiplier[1].SetActive(true);
        yield return new WaitForSeconds(0.5f);
        BettingMulltiplier[2].SetActive(true);
    }

    private void panelup()
    {
        BettingPanel.DOKill();
        Debug.Log("did it work");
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
       if(iscredit == true ||  ispayout == true)
        {
            S_AudioManager.instance.playCreditsSound();
        }
       else
        {
            S_AudioManager.instance.stopCreditsSound();
        }
    }
   


    private void Wincondition()
    {

    }

    private void losecondition()
    {

    }
  
   private void AuraCircling()
    {
        Auraspheres[0].DORotate( new Vector3(0,0,rotationValue), 2f).SetLoops(  -1,loopType:LoopType.Yoyo).SetEase(Ease.InOutSine);
        Auraspheres[1].DORotate( new Vector3(0,0,-rotationValue), 2f).SetLoops(  -1,loopType:LoopType.Yoyo).SetEase(Ease.InOutSine);

    }

    // Update is called once per frame
    void Update()
    {
        CheckCreditMoney();
    }


}
