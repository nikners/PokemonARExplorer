using UnityEngine;

public class VuforiaCardDetector : MonoBehaviour
{
    private ShowButtons showButtonsScript;
    
    void Start()
    {
        // Find the Manager object
        showButtonsScript = GameObject.Find("Manager").GetComponent<ShowButtons>();
    }

    // Vuforia calls this when card is detected
    public void OnTrackableFound()
    {
        // Get the name of this card
        string cardName = gameObject.name;
        
        // Tell ShowButtons which card was found
        showButtonsScript.OnCardDetected(cardName);
    }
}