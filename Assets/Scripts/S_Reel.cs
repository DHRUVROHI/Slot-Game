using NUnit.Framework.Constraints;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Rendering;

public class S_Reel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   // RectTransform reelTransform;
    [SerializeField] RectTransform slotWindow;
    [SerializeField] RectTransform slotitem;

    [SerializeField] float spinspeed = 900f;
    [SerializeField] float stopduration = 0.95f;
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
        Vector2 pos = slotitem.anchoredPosition;
        pos.y -= spinspeed * Time.deltaTime;
        if(pos.y < -16f)
        {
            pos.y = 508f;
        }
        slotitem.anchoredPosition = pos;
    }


    public void movereel(S_Reel reel)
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
       // StopAllCoroutines();
       if (!isspinning) return;
        S_Symbol[] symbol = slotitem.GetComponentsInChildren<S_Symbol>();
        S_Symbol symbolget = null;

        if(symbol != null)
        {
            foreach (S_Symbol desiredsymbol in symbol)
            {

                if (desiredsymbol.slotselements == outcome)
                {
                    isspinning = false;
                   symbolget = desiredsymbol;
                  

                  // slotitem.position += slotWindow.TransformVector(difference);
                    //Vector3 targetposition = slotitem.anchoredPosition + 
                    //                         slotWindow.InverseTransformVector(slotWindow.TransformVector(difference));
                    
                    break;
                }
            }
            Vector2 symbolposition = slotWindow.InverseTransformPoint(symbolget.transform.position);
            Vector2 windowCenter = slotWindow.rect.center;
            Vector2 difference = windowCenter - symbolposition;
            Vector3 targetposition = slotitem.position + slotWindow.TransformVector(difference);
            stoptween = slotitem.DOMove(targetposition, stopduration).SetEase(Ease.Linear);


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
