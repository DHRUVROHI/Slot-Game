using System;
using TMPro;
using UnityEngine;

public class S_UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] TMP_Text Credits;
    [SerializeField] TMP_Text Payouts;

    [SerializeField] int credits = 30;
    [SerializeField] int payouts = 0;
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

    private void updatecredits(bool isjackpot)
    {
        

        credits -= 10;
        Credits.text = "" + credits;
    }

    private void updatepayouts(bool isjackpot)
    {

        if (isjackpot)
        {
            payouts += 50;
        }
        else
        {
            payouts += 0;
        }
       
        Payouts.text = "" + payouts;
    }
    void Start()
    {
        Credits.text = "" + credits;
        Payouts.text = "" + payouts;
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
