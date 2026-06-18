using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed;
    
    private float hAxis;
    private float vAxis;
    private bool wDown;

    private Vector3 moveVec;

    private Animator anim;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        hAxis = Input.GetAxisRaw("Horizontal");
        vAxis = Input.GetAxisRaw("Vertical");
        wDown = Input.GetButton("Walk");
        
        moveVec = new Vector3(hAxis, 0, vAxis).normalized;

        transform.position += moveVec * ((speed * (wDown ? 0.3f : 1f)) * Time.deltaTime);
        
        anim.SetBool("isRun", moveVec != Vector3.zero);
        anim.SetBool("isWalk", wDown);
        
        transform.LookAt(transform.position + moveVec);
    }
}
