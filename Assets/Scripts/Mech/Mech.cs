using UnityEngine;

public class Mech : MonoBehaviour
{
    [SerializeField] private PlayerController mechController;
    [SerializeField] private Camera mechCamera;
    [SerializeField] private Transform exitPoint;

    public Transform ExitPoint => exitPoint;

    private void Awake()
    {
        mechController.enabled = false;
        mechCamera.enabled = false;
    }

    public void Enter()
    {
        mechController.enabled = true;
        mechCamera.enabled = true;
    }

    public void Exit()
    {
        mechController.enabled = false;
        mechCamera.enabled = false;
    }
}