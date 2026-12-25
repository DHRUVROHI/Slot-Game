
using UnityEditor;
using UnityEngine;

public class S_SlotMachineOutcome : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //UI Manager Actions
    public static System.Action<bool> credits;
    public static System.Action<bool> payouts;
    //slot objects
    public SlotObjects[] slot1;
    public SlotObjects[] slot2;
    public SlotObjects[] slot3;
    SlotObjects[,] slotitems = new SlotObjects[3,3];
    private SlotObjects firstSlotObjectsOutcome;
    private SlotObjects secondSlotObjectsOutcome;
    private SlotObjects thirdSlotObjectsOutcome;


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
         for(int i = 0; i <slotitems.GetLength(0); i++)
        {
             
            if(i == 0)
            {
                firstSlotObjectsOutcome = slotitems[UnityEngine.Random.Range(0, 3) , UnityEngine.Random.Range(0,3)];
            }
            if (i == 1)
            {
                secondSlotObjectsOutcome = slotitems[UnityEngine.Random.Range(0, 3), UnityEngine.Random.Range(0, 3)];
            }
            if (i == 1)
            {
                thirdSlotObjectsOutcome = slotitems[UnityEngine.Random.Range(0, 3), UnityEngine.Random.Range(0, 3)];
            }
        }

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
