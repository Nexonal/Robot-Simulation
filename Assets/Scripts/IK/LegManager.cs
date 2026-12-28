using UnityEngine;

public class LegManager : MonoBehaviour
{
    public IKSolver[] legs;

    private int currentLeg = 0;

    public bool CanStep(IKSolver leg)
    {
        return legs[currentLeg] == leg;
    }

    public void FinishedStep(IKSolver leg)
    {
        if (legs[currentLeg] == leg)
        {
            currentLeg++;

            if (currentLeg >= legs.Length)
                currentLeg = 0;
        }
    }
}
