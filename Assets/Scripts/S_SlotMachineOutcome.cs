
using System.Collections;
using UnityEditor;
using UnityEngine;

public class S_SlotMachineOutcome : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //UI Manager Actions
    public static System.Action<bool> credits;
    public static System.Action<bool , int> payouts;

    //reel move action
    public static System.Action movereel;
    public static System.Action<int> slowmovereel;


    //lever action
    public static System.Action lever;

    //slot objects
    [Header("Slots Object")]
    public SlotObjects[] slot1;
    public SlotObjects[] slot2;
    public SlotObjects[] slot3;
    SlotObjects[,] slotitems = new SlotObjects[3,4];

    // slots outcome
    private SlotObjects firstSlotObjectsOutcome;
    private SlotObjects secondSlotObjectsOutcome;
    private SlotObjects thirdSlotObjectsOutcome;

    // reels
    [Header("reel Object")]
    [SerializeField] S_Reel[] reel;

    bool isreelstart;

    private void OnEnable()
    {
        S_UIManager.betamountset += isreelslot;
    }
    private void OnDisable()
    {
        S_UIManager.betamountset -= isreelslot;
    }

    public void pushslots() // Pushing slots in the 2d array of slotitems
    {
        for (int i = 0; i < slotitems.GetLength(0); i++)
        {

            for(int j = 0; j < slotitems.GetLength(1); j++)
            {

                if(i == 0) slotitems[i, j] = slot1[j];
                if (i == 1) slotitems[i, j] = slot2[j];
                if (i == 2) slotitems[i, j] = slot3[j];

            }
        }
    }

    public void isreelslot() // functon to make the bool isreelstart true 
    {
        isreelstart = true;
    }

    public void reelslot() // starting the reelslot :- attached to a button
    {
        if(isreelstart)
        {
            StartCoroutine(startreelslot()); 
        }
       
    }
    IEnumerator startreelslot()
    {

        isreelstart = false;

        lever?.Invoke(); // invoking the lever animation

        S_AudioManager.instance.playLeverPullSound(); // playing the lever pull sound

        yield return new WaitForSeconds(1.5f);

        // starting the reel roll 
        S_AudioManager.instance.playGambleroll();

        movereel.Invoke();
     
        for (int i = 0; i < slotitems.GetLength(0); i++)
        {

            if (i == 0) // check columns 1 
            {
                firstSlotObjectsOutcome = slotitems[i, UnityEngine.Random.Range(0, 4)]; // Generating an random outcome

            }



            if (i == 1) // check columns 2 
            {
                secondSlotObjectsOutcome = slotitems[i, UnityEngine.Random.Range(0, 4)]; // Generating an random outcome
            }



            if (i == 2) // check columns 3
            {
                thirdSlotObjectsOutcome = slotitems[i, UnityEngine.Random.Range(0, 4)]; // Generating an random outcome 

            }
        }
        // applying reel stop
        yield return new WaitForSeconds(1.5f);
        reel[0].stopatsymbol(firstSlotObjectsOutcome); 

        yield return new WaitForSeconds(1.1f);
        reel[1].stopatsymbol(secondSlotObjectsOutcome);

        yield return new WaitForSeconds(1.2f);
        reel[2].stopatsymbol(thirdSlotObjectsOutcome);

        yield return new WaitForSeconds(1.3f);

        S_AudioManager.instance.stopGambleroll();
        S_AudioManager.instance.playGamblerollend();

        yield return new WaitForSeconds(1f);

        // slots outcome conditions

        if (firstSlotObjectsOutcome != null && secondSlotObjectsOutcome != null && thirdSlotObjectsOutcome != null)
        {
           
            if (firstSlotObjectsOutcome.slotindex == secondSlotObjectsOutcome.slotindex && secondSlotObjectsOutcome == thirdSlotObjectsOutcome)
            {
                // condition : jackpot (All 7)
                if (firstSlotObjectsOutcome.slotindex == 4)
                {
                    Debug.Log(firstSlotObjectsOutcome + " " + firstSlotObjectsOutcome.slotindex + " " + secondSlotObjectsOutcome + " " +
                    secondSlotObjectsOutcome.slotindex + " " + thirdSlotObjectsOutcome + " " + thirdSlotObjectsOutcome.slotindex);
                    Debug.Log("JackPot");
                    S_AudioManager.instance.playjackpotSound();
                    credits?.Invoke(true);
                    payouts.Invoke(true, 7000);
                }

                // condition : cherry
                else if (firstSlotObjectsOutcome.slotindex == 1)
                {
                    credits?.Invoke(false);
                    payouts.Invoke(true, 500);
                }
                // condition :  Bell
                else if (firstSlotObjectsOutcome.slotindex == 2)
                {
                    credits?.Invoke(false);
                    payouts.Invoke(true, 700);
                }
                // condition :  Bar
                else if (firstSlotObjectsOutcome.slotindex == 3)
                {
                    credits?.Invoke(false);
                    payouts.Invoke(true, 900);
                }

            }

            //condition : 1 bar in any 3 reel
            else if (firstSlotObjectsOutcome.slotindex == 3 || secondSlotObjectsOutcome.slotindex == 3 || thirdSlotObjectsOutcome.slotindex == 3)
            {
                credits?.Invoke(false);
                payouts.Invoke(true, 100);
            }

            //condition : 2 bars in any 3 reel

            else if ((firstSlotObjectsOutcome.slotindex == 3 && secondSlotObjectsOutcome.slotindex == 3) ||
               (secondSlotObjectsOutcome.slotindex == 3 && thirdSlotObjectsOutcome.slotindex == 3)
               || (firstSlotObjectsOutcome.slotindex == 3 && thirdSlotObjectsOutcome.slotindex == 3))
            {
                credits?.Invoke(false);
                payouts.Invoke(true, 250);
            }

            //condition : if nothing matched
            else
            {


                Debug.Log(firstSlotObjectsOutcome + " " + firstSlotObjectsOutcome.slotindex + " " + secondSlotObjectsOutcome + " " +
                secondSlotObjectsOutcome.slotindex + " " + thirdSlotObjectsOutcome + " " + thirdSlotObjectsOutcome.slotindex);
                credits?.Invoke(false);
                payouts?.Invoke(false, 0);


            }
       
        }
       

    }

   


    void Start()
    {
        Debug.Log(slotitems.Length);
        pushslots();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
