using UnityEngine;

public class PedestalTrigger : MonoBehaviour
{
    public string expectedObjectName;
    public ColorPedestalRoom roomManager;

    private bool isMatched = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isMatched) return;

        if (other.gameObject.name == expectedObjectName)
        {
            isMatched = true;
            roomManager.RegisterMatch();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!isMatched) return;

        if (other.gameObject.name == expectedObjectName)
        {
            isMatched = false;
            roomManager.UnregisterMatch();
        }
    }
}