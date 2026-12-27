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
    
    [Header("SlotWindow")]
    [SerializeField] RectTransform slotWindow;
    [SerializeField] RectTransform slotitem;

    [Header("spin settings")]
    [SerializeField] float spinspeed = 900f;
    [SerializeField] float stopduration = 1.5f;

   
    bool isspinning;

    Tween stoptween;
  

    private void OnEnable()
    {
        S_SlotMachineOutcome.movereel += movereel;
      
    }
    private void OnDisable()
    {
        S_SlotMachineOutcome.movereel -= movereel;
        stoptween.Kill();
    }
   
  

    // Update is called once per frame
    void Update()
    {
        if (!isspinning) return;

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

        stoptween?.Kill();
        isspinning = true;

    }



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



 


}
