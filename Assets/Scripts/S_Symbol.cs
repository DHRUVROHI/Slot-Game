using UnityEngine;
using UnityEngine.UI;

public class S_Symbol : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Slot Element")]
    public SlotObjects slotselements;
    Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
        image.sprite = slotselements.slotsprite;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
