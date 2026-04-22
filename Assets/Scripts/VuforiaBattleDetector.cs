using UnityEngine;

public class VuforiaBattleDetector : MonoBehaviour
{
    private DualCardDetector dualCardDetector;
    
    void Start()
    {
        // Find the DualCardDetector on the Manager object
        dualCardDetector = GameObject.Find("Manager").GetComponent<DualCardDetector>();
        if (dualCardDetector == null)
        {
            Debug.LogError("❌ Could not find DualCardDetector on Manager!");
        }
        else
        {
            Debug.Log("✅ VuforiaBattleDetector connected to DualCardDetector");
        }
    }

    // ⚠️ IMPORTANT: This must be PUBLIC for Vuforia to see it!
    public void OnTrackableFound()
    {
        string cardName = gameObject.name;
        Debug.Log($"🎯 VuforiaBattleDetector: Card FOUND - {cardName}");
        
        if (dualCardDetector != null)
        {
            dualCardDetector.OnTrackableFound(cardName);
        }
        else
        {
            Debug.LogError("❌ DualCardDetector is null!");
        }
    }
    
    // ⚠️ IMPORTANT: This must be PUBLIC for Vuforia to see it!
    public void OnTrackableLost()
    {
        string cardName = gameObject.name;
        Debug.Log($"❌ VuforiaBattleDetector: Card LOST - {cardName}");
        
        if (dualCardDetector != null)
        {
            dualCardDetector.OnTrackableLost(cardName);
        }
    }
}