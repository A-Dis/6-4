using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitychanAnimation : MonoBehaviour
{
    private Animator animator;
    private string runStr = "isRun";
    private string jumpStr = "isJump";
    private string SlideStr = "isSlide";
    private string RightStr = "isRight";
    private string LeftStr = "isLeft";
    private string TurnStr = "isTurn";
    private KeyCode[] keys = { KeyCode.UpArrow, KeyCode.RightArrow, KeyCode.DownArrow, KeyCode.LeftArrow };
    private int previousIndex = -1;
    private int currentIndex = -1;


    void Start()
    {
        // 自身のAnimatorを習得する
        this.animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Wキーを押下中
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow) )
        {
            float cuurrent_speed = this.animator.GetFloat("Speed");
            float speed = Mathf.Clamp(cuurrent_speed + Time.deltaTime * 0.2f, 0.0f, 1.0f);
            // Wait→Run
            this.animator.SetFloat("Speed", speed);
        }
        else
        {
            // Run→Wait
            //this.animator.SetBool(runStr, false);
            float cuurrent_speed = this.animator.GetFloat("Speed");
            float speed = Mathf.Clamp(cuurrent_speed - Time.deltaTime * 0.5f, 0.0f, 1.0f);
            // Wait→Run
            this.animator.SetFloat("Speed", speed);
        }

        // スペースキーを押下時
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Wait or Run→Jump
            this.animator.SetBool(jumpStr, true);
        }
        else
        {
            // Jump→Wait or Run
            this.animator.SetBool(jumpStr, false);
        }
        if (Input.GetKey(KeyCode.LeftControl))
        {
            // Wait or Run→Jump
            this.animator.SetBool(SlideStr, true);
        }
        else
        {
            // Jump→Wait or Run
            this.animator.SetBool(SlideStr, false);
        }
    }


}
