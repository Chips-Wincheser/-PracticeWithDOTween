using DG.Tweening;
using UnityEngine;

public class ChangeColor : MotionBase
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _color;

    private void Start()
    {
        _spriteRenderer.DOColor(_color, Duration).SetLoops(Repeats, LoopType);
    }
}
