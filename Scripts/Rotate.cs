using DG.Tweening;
using UnityEngine;

public class Rotate : MotionBase
{
    [SerializeField] private Vector3 _position;

    private void Start()
    {
        transform.DORotate(_position, Duration).SetLoops(Repeats, LoopType);
    }
}
