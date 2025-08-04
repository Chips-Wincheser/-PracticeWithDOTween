using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ChangeText : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private LoopType _loopType;

    private float _duration=3f;

    private void Start()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_text.DOText("Этот текст был заменен", _duration));
        sequence.Append(_text.DOText("Этот текст был дополнен", _duration).SetRelative());
        sequence.Append(_text.DOText("Этот текст был заменен с перебором", _duration, true, ScrambleMode.All));
        
        sequence.SetLoops(-1, _loopType);
    }
}
