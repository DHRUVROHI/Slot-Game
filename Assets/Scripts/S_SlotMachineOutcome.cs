
using System.Collections;
using UnityEditor;
using UnityEngine;

public class S_SlotMachineOutcome : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //UI Manager Actions
    public static System.Action<bool> credits;
    public static System.Action<bool> payouts;

    //reel move action
    public static System.Action<S_Reel> movereel;
    public static System.Action<int> slowmovereel;


    //lever action
    public static System.Action lever;

    //slot objects
    public SlotObjects[] slot1;
    public SlotObjects[] slot2;
    public SlotObjects[] slot3;
    SlotObjects[,] slotitems = new SlotObjects[3,3];
    private SlotObjects firstSlotObjectsOutcome;
    private SlotObjects secondSlotObjectsOutcome;
    private SlotObjects thirdSlotObjectsOutcome;
    [SerializeField] S_Reel[] reel;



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

    public void reelslot()
    {
       
        StartCoroutine(startreelslot());
    }
   IEnumerator startreelslot()
    {

        lever?.Invoke();
        yield return new WaitForSeconds(1f);

        //movereel.Invoke(reel[0]);
        //movereel.Invoke(reel[1]);
        //movereel.Invoke(reel[2]);

        //yield return new WaitForSeconds(1.5f);
        movereel.Invoke(reel[0]);
        movereel.Invoke(reel[1]);
        movereel.Invoke(reel[2]);

        for (int i = 0; i < slotitems.GetLength(0); i++)
        {
        
            if (i == 0)
            {
                firstSlotObjectsOutcome = slotitems[i , UnityEngine.Random.Range(0,3)];
               
            }

           // yield return new WaitForSeconds(2f);

            if (i == 1)
            {
                secondSlotObjectsOutcome = slotitems[i, UnityEngine.Random.Range(0, 3)];
            }

            // yield return new WaitForSeconds(0.25f);

            if (i == 2 )
            {
                thirdSlotObjectsOutcome = slotitems[i, UnityEngine.Random.Range(0, 3)];
              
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

                Debug.Log(firstSlotObjectsOutcome + " " + firstSlotObjectsOutcome.slotindex + " " + secondSlotObjectsOutcome + " " +
                                   secondSlotObjectsOutcome.slotindex + " " + thirdSlotObjectsOutcome + " " + thirdSlotObjectsOutcome.slotindex);
                Debug.Log("JackPot");
                credits?.Invoke(false);
                payouts.Invoke(true);

            }
            else
            {


                Debug.Log(firstSlotObjectsOutcome + " " + firstSlotObjectsOutcome.slotindex + " " + secondSlotObjectsOutcome + " " +
                    secondSlotObjectsOutcome.slotindex + " " + thirdSlotObjectsOutcome + " " + thirdSlotObjectsOutcome.slotindex);
                credits?.Invoke(false);
                payouts?.Invoke(false);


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
