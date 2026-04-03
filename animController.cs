using UnityEngine;

public class animController : MonoBehaviour
{
    private Animator anim;
    private bool isOpen = false;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void toggleOpenClose()
    {
        isOpen = !isOpen;
        if(isOpen){
            anim.SetTrigger("show");
        }else{
            anim.SetTrigger("hide");
        }
    }
}