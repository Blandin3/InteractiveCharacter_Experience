using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAnimationController : MonoBehaviour
{
    private Animator animator;
    public States[] states;
    private int currentIndex = 0;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (GameManager.Instance.activeCharacter ==  gameObject && Input.GetKeyDown(KeyCode.Space))
        {
            CycleAnimation();
        }
    }

    public void CycleAnimation()
    {
        currentIndex = (currentIndex + 1) % states.Length;
        PlayCurrentAnimation();
    }

    private void PlayCurrentAnimation()
    {
        var state = states[currentIndex];
        animator.SetBool("isDancing", state.isDancing);
        animator.SetInteger("animationIndex", currentIndex);
        AudioManager.instance.StopAll();

        if (!string.IsNullOrEmpty(state.soundName))
        {
            AudioManager.instance.Play(state.soundName);
        }
    }

    public void ResetToIdle()
    {
        currentIndex = 0;
        animator.SetBool("isDancing", false);
        animator.SetInteger("animationIndex", 0);
    }

}