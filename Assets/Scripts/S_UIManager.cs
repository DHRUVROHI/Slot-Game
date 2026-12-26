using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class S_UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] TMP_Text Credits;
    [SerializeField] TMP_Text Payouts;
    [SerializeField] GameObject betamount;
    [SerializeField] GameObject Howmuchdoyouwanttobet;
   

    [SerializeField] int credits = 500;
    [SerializeField] int payouts = 0;
    [SerializeField] float timeinterval = 0.025f;
    int BetAmount = 100;

    [Header("BettingPanel")]
    [SerializeField] private RectTransform BettingPanel;
    [SerializeField] private float BettingpanelmoveY;
    [SerializeField] private float panelmovetime;
    [SerializeField] private GameObject[] BettingMulltiplier;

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
    }

    public void BetMultiplier(int multiplier)
    {
        BetAmount *= multiplier;
        betamountset?.Invoke();
        panelDown();
    }

    private void updatecredits()
    {
       
        StartCoroutine(startupdatecredits());
     
    }

    IEnumerator startupdatecredits()
    {
        
       
        for (int i = 1; i <= BetAmount; i++)
        {
           
            credits -= 1;
            Credits.text = "Credits : " + credits;
            yield return new WaitForSeconds(timeinterval);
        }

        if(credits <= 0)
        {
            losecondition();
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
        int temp = pay;

        for (int i = 1; i <= temp; i++)
        {
            payouts += 1;
            Payouts.text = "Payouts : " + payouts;
            yield return new WaitForSeconds(timeinterval);
        }
        yield return new WaitForSeconds(1f);

        for (int i = 1; i <= payouts; i++)
        {

            credits += 1;
            payouts -= 1;
            Credits.text = "Credits : " + credits;
            Payouts.text = "Payouts : " + payouts;
            yield return new WaitForSeconds(timeinterval);
        }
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
        BettingPanel.DOAnchorPosY(BettingpanelmoveY, panelmovetime).SetEase(Ease.InOutSine);
    }
    private void panelDown()
    {
        BettingPanel.DOKill();
        BettingPanel.DOAnchorPosY(BettingpanelmoveY, panelmovetime).SetEase(Ease.Linear);

    }




    private void Wincondition()
    {

    }

    private void losecondition()
    {

    }
  
  

    // Update is called once per frame
    void Update()
    {
        
    }


}
