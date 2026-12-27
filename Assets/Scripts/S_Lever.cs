using UnityEngine;

public class S_LeverAnimatin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Animator leveranimator;


    private void OnEnable()
    {
        S_SlotMachineOutcome.lever += Onleverpull; 
    }

    private void OnDisable()
    {
        S_SlotMachineOutcome.lever -= Onleverpull;
    }
  
    
    public void Onleverpull()
    {
        leveranimator.SetTrigger("pull lever");
    }
    void Start()
    {
      leveranimator = GetComponent<Animator>(); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
