using NUnit.Framework.Constraints;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Rendering;
using Mono.Cecil.Cil;

public class S_Reel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // RectTransform reelTransform;
    [Header("SlotWindow")]
    [SerializeField] RectTransform slotWindow;
    [SerializeField] RectTransform slotitem;

    [Header("spin settings")]
    [SerializeField] float spinspeed = 900f;
    [SerializeField] float stopduration = 1.5f;

   
    bool isspinning;

    Tween stoptween;
  //  float timeinterval;

    private void OnEnable()
    {
        S_SlotMachineOutcome.movereel += movereel;
      //  S_SlotMachineOutcome.slowmovereel += startslowmovereel;
    }
    private void OnDisable()
    {
        S_SlotMachineOutcome.movereel -= movereel;
        stoptween.Kill();
    }
    private void Awake()
    {
       // reelTransform = GetComponent<RectTransform>();
    }
    void Start()
    {
     
    }

    // Update is called once per frame
    void Update()
    {
        if (!isspinning) return;

        //foreach(S_Symbol symbol in reelssymbols)
        //{
        //    Vector2 symbolposition = slotWindow.InverseTransformPoint(symbol.transform.position);




        //        symbolposition.y -= spinspeed * Time.deltaTime; // moving symbol downward


        //    if (symbolposition.y > slotitem.rect.height)
        //    {
        //        symbolposition.y +=  150 * 15;
        //    }

        //    symbol.transform.position = slotWindow.TransformPoint(symbolposition);
        //}

        Vector2 pos = slotitem.anchoredPosition;
        pos.y -= spinspeed * Time.deltaTime;
        if (pos.y < -200f)
        {
            pos.y = 1921f;
        }
        slotitem.anchoredPosition = pos;
    }


    public void movereel()
    {
        // RectTransform reelTransform = reel.GetComponent<RectTransform>();
      
        stoptween?.Kill();
        isspinning = true;
        //if(isspinning)
       // StartCoroutine(movereelsequence(reelTransform));

   
    }

    //IEnumerator movereelsequence(RectTransform reelTransform)
    //{
    //    timeinterval = 0.025f;

    //    for (int i = 0; i < 38; i++)
    //    {
    //        Vector2 pos = reelTransform.anchoredPosition;
    //        if (pos.y < -16)
    //        {
    //            pos.y = 508f;
    //        }
    //        pos.y -= 25;
    //        reelTransform.anchoredPosition = pos;
    //        yield return new WaitForSeconds(timeinterval);
    //    }
    //}

    public void stopatsymbol(SlotObjects outcome)
    {
       
       if (!isspinning) return;
        S_Symbol[] symbols = slotitem.GetComponentsInChildren<S_Symbol>(); // passing symbols in a array

        S_Symbol symbol = null; // null symbol variable to store the actual symbol outcome 

        float closestdistance = float.MaxValue; // to check the symbol closest distance

        if(symbols != null)
        {
            foreach (S_Symbol desiredsymbol in symbols)
            {

                if (desiredsymbol.slotselements != outcome) continue;

                //get the desired symbol positon
                Vector2 symbolcurrentposition = slotWindow.InverseTransformPoint(desiredsymbol.transform.position);

                //checking the differnce between the slotwindow center and symbol current position in y axis
                float distance = slotWindow.rect.center.y - symbolcurrentposition.y;

                //only taking the symbol which is greater then and equals to 0 and less then closest distance
                if (distance >= 0 && distance < closestdistance) // 
                {
                    closestdistance = distance; // recalculating distance every iteration as we get the closest distance from the symbol distance
                    symbol = desiredsymbol; // reallocating desired symbol every iteration to get the closest symbol
                }
                  

                
            }

            if (symbol == null) return;

            // getting the symbol position
            Vector2 symbolposition = slotWindow.InverseTransformPoint(symbol.transform.position);

            //slot window center positon
            Vector2 windowCenter = slotWindow.rect.center;

            //distance between windowcenter and symbol position
            Vector2 difference = windowCenter - symbolposition;

            isspinning = false; // stopping spinning of the wheel

            // calculating target position respetive to the reel position
            Vector3 targetposition = slotitem.position + slotWindow.TransformVector(difference);

            //tweening the reel with dottween for smooth animation
            stoptween = slotitem.DOMove(targetposition, stopduration).SetEase(Ease.OutCubic);


        }
    }



    //public void startslowmovereel(int randomtime)
    //{
    //    StartCoroutine(slowingmovereel(randomtime));


    //}

    //IEnumerator slowingmovereel(int random_time)
    //{
    //    Vector2 pos = reelTransform.anchoredPosition;
    //    for (int i = 0; i < random_time; i++)
    //    {
           
    //        if (pos.y < -16)
    //        {
    //            pos.y = 508f;
    //        }
    //        pos.y -= 25;
    //        reelTransform.anchoredPosition = pos;
    //        yield return new WaitForSeconds(timeinterval);
    //    }
    //    pos.y = Mathf.Lerp(pos.y, 508f, 0.2f);
    //    reelTransform.anchoredPosition = pos;
        
    //}


}
