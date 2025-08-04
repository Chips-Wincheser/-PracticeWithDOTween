using DG.Tweening;
using UnityEngine;

public class Mover : MotionBase
{
    [SerializeField] private Vector3 _position;

    private void Start()
    {
        transform.DOMove(_position, Duration).SetLoops(Repeats,LoopType);
    }
}
