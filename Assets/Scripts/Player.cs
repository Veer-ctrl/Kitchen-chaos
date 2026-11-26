// using System.Numerics;
using NUnit.Framework;
using UnityEngine;

public class Player : MonoBehaviour
{

    //    private bool isMoving ;

    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float turnSpeed = 10f;
    private bool isWalking;
    [SerializeField] private GameInput gameInput;
    private bool isMoving;
    [SerializeField] private LayerMask countersLayerMask; 
    Vector3 lastDir;


  void Start()
  {
    gameInput.OnInteractAction += GameInput_OnInteractAction;
  }


  private void GameInput_OnInteractAction()
  {
      float MaxDistance = 2f;
        Vector2 InputPosition = gameInput.GetVectorPosition();
        Vector3 movDir = new Vector3(InputPosition.x, 0f, InputPosition.y);

        if (movDir != Vector3.zero)
        {
            lastDir = movDir;
        }


        if (Physics.Raycast(transform.position, lastDir,out RaycastHit hits, MaxDistance, countersLayerMask))
        {
           if( hits.transform.TryGetComponent(out ClearCounter clearCounter))
            {
                clearCounter.interact();
            }            
            
        }
  }

  private void Update()
    {
        HandleMovement();
        HandleInteraction();
    }

    private void HandleInteraction()
    {
        float MaxDistance = 2f;
        Vector2 InputPosition = gameInput.GetVectorPosition();
        Vector3 movDir = new Vector3(InputPosition.x, 0f, InputPosition.y);

        if (movDir != Vector3.zero)
        {
            lastDir = movDir;
        }


        if (Physics.Raycast(transform.position, lastDir,out RaycastHit hits, MaxDistance, countersLayerMask))
        {
           if( hits.transform.TryGetComponent(out ClearCounter clearCounter))
            {
                // clearCounter.interact();
            }            
            
        }
    }

    private void HandleMovement()
    {
        float PlayerSize = 0.7f;
        float PlayerHeight = 2f;
        Vector2 InputPosition = gameInput.GetVectorPosition();
        Vector3 movDir = new Vector3(InputPosition.x, 0f, InputPosition.y);
        isMoving = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * PlayerHeight, PlayerSize, movDir, moveSpeed * Time.deltaTime);

        if (!isMoving)
        {
            Vector3 movDirX = new Vector3(movDir.x, 0, 0).normalized;
            isMoving = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * PlayerHeight, PlayerSize, movDirX, moveSpeed * Time.deltaTime);

            if (isMoving)
            {
                movDir = movDirX;
            }
            else
            {
                Vector3 movDirZ = new Vector3(0, 0, movDir.z).normalized;
                isMoving = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * PlayerHeight, PlayerSize, movDirZ, moveSpeed * Time.deltaTime);

                if (isMoving)
                {
                    movDir = movDirZ;
                }
                else
                {
                    //can not move in any direction
                }
            }
        }

        if (isMoving)
        {
            transform.position += (movDir * Time.deltaTime * moveSpeed);
        }


        isWalking = movDir != Vector3.zero;
        if (movDir != Vector3.zero)
        {
            transform.forward = Vector3.Slerp(
                transform.forward,
                movDir,
                Time.deltaTime * turnSpeed
            );
        }
    }




    public bool IsWalking()
    {
        return isWalking;
    }
}
