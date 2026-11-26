using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
 
   private Animator animator ;
   [SerializeField] private Player player ; 

  void Awake()
  {
    animator = GetComponent<Animator>();
  }
  void Update()
  {
    animator.SetBool("IsWalking",player.IsWalking());
  }
}
