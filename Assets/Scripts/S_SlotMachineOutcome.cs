
using System.Collections;
using UnityEditor;
using UnityEngine;

public class S_SlotMachineOutcome : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //UI Manager Actions
    public static System.Action credits;
    public static System.Action<bool , int> payouts;

    //reel move action
    public static System.Action movereel;
    public static System.Action<int> slowmovereel;


    //lever action
    public static System.Action lever;

    //slot objects
    public SlotObjects[] slot1;
    public SlotObjects[] slot2;
    public SlotObjects[] slot3;
    SlotObjects[,] slotitems = new SlotObjects[3,4];
    private SlotObjects firstSlotObjectsOutcome;
    private SlotObjects secondSlotObjectsOutcome;
    private SlotObjects thirdSlotObjectsOutcome;
    [SerializeField] S_Reel[] reel;

    bool isreelstart;

    private void OnEnable()
    {
        S_UIManager.betamountset += isreelslot;
    }

    public void pushslots()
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

    public void isreelslot()
    {
        isreelstart = true;
    }

    public void reelslot()
    {
        if(isreelstart)
        {
            StartCoroutine(startreelslot());
        }
       
    }
   IEnumerator startreelslot()
    {

        isreelstart = false;
        lever?.Invoke();
        yield return new WaitForSeconds(1f);
        movereel.Invoke();
        movereel.Invoke();
        movereel.Invoke();

        for (int i = 0; i < slotitems.GetLength(0); i++)
        {
        
            if (i == 0)
            {
                firstSlotObjectsOutcome = slotitems[i , UnityEngine.Random.Range(0,4)];
               
            }

         

            if (i == 1)
            {
                secondSlotObjectsOutcome = slotitems[i, UnityEngine.Random.Range(0, 4)];
            }

            

            if (i == 2 )
            {
                thirdSlotObjectsOutcome = slotitems[i, UnityEngine.Random.Range(0, 4)];
              
            }
        }
        yield return new WaitForSeconds(1.5f);
        reel[0].stopatsymbol(firstSlotObjectsOutcome);
       
        yield return new WaitForSeconds(1.1f);
        reel[1].stopatsymbol(secondSlotObjectsOutcome);
        
        yield return new WaitForSeconds(1.2f);
        reel[2].stopatsymbol(thirdSlotObjectsOutcome);

        yield return new WaitForSeconds(1.3f);

        if (firstSlotObjectsOutcome != null && secondSlotObjectsOutcome != null && thirdSlotObjectsOutcome != null)
        {
            if (firstSlotObjectsOutcome.slotindex == secondSlotObjectsOutcome.slotindex && secondSlotObjectsOutcome == thirdSlotObjectsOutcome)
            {
                if(firstSlotObjectsOutcome.slotindex == 4)
                {
                    Debug.Log(firstSlotObjectsOutcome + " " + firstSlotObjectsOutcome.slotindex + " " + secondSlotObjectsOutcome + " " +
                    secondSlotObjectsOutcome.slotindex + " " + thirdSlotObjectsOutcome + " " + thirdSlotObjectsOutcome.slotindex);
                    Debug.Log("JackPot");
                    credits?.Invoke();
                    payouts.Invoke(true , 7000);
                }
               else if(firstSlotObjectsOutcome.slotindex == 1)
                {
                    credits?.Invoke();
                    payouts.Invoke(true , 200);
                }

                else if (firstSlotObjectsOutcome.slotindex == 2)
                {
                    credits?.Invoke();
                    payouts.Invoke(true , 500 );
                }
                else if (firstSlotObjectsOutcome.slotindex == 3)
                {
                    credits?.Invoke();
                    payouts.Invoke(true , 5000);
                }

            }

            else if (firstSlotObjectsOutcome.slotindex == 3 || secondSlotObjectsOutcome.slotindex == 3 || thirdSlotObjectsOutcome.slotindex == 3)
            {
                credits?.Invoke();
                payouts.Invoke(true, 100);
            }

            else
            {


                Debug.Log(firstSlotObjectsOutcome + " " + firstSlotObjectsOutcome.slotindex + " " + secondSlotObjectsOutcome + " " +
                secondSlotObjectsOutcome.slotindex + " " + thirdSlotObjectsOutcome + " " + thirdSlotObjectsOutcome.slotindex);
                credits?.Invoke();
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
