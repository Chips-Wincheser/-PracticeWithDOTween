using DG.Tweening;
using UnityEngine;

public class Scale : MotionBase
{
    [SerializeField] private Vector3 _position;

    private void Start()
    {
        transform.DOScale(_position, Duration).SetLoops(Repeats, LoopType);
    }
}
