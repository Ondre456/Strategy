
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class RandomAnimationOffset : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        _animator.Play(0, 0, Random.value);
    }
}
