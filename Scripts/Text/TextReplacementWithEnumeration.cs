using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TextReplacementWithEnumeration : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private LoopType _loopType;

    private int _repeats = 20;

    private float _duration = 3f;

    private void Start()
    {
        _text.DOText("Этот текст был заменен с перебором", _duration,true,ScrambleMode.All).SetLoops(_repeats, _loopType);
    }
}
