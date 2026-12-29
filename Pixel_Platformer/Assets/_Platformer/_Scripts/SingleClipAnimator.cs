using System;
using System.Collections;
using UnityEngine;

namespace PixelPlatformer
{
    [Serializable]
    public class SingleClipAnimator
    {
        public MonoBehaviour monoBehaviour;
        public SpriteRenderer _renderer;
        public Sprite[] _sprites;
        public bool _loop;
        public int _frameRate = 12;
        private int _keyFrame;
        private Coroutine _coroutine;

        public event Action OnComplete;

        public void PlayClip(Action onComplete = null)
        {
            if (_coroutine != null)
                StopClip();

            _coroutine = monoBehaviour.StartCoroutine(PlayClipRoutine(onComplete));
        }

        public void StopClip()
        {
            if (_coroutine == null) return;

            monoBehaviour.StopCoroutine(_coroutine);
            _coroutine = null;
        }

        private IEnumerator PlayClipRoutine(Action onCompleteAction = null)
        {
            _keyFrame = 0;
            var elapsedTime = 0f;
            var targetDeltaTime = 1f / _frameRate;

            // show the first frame right away instead of waiting one frame interval
            _renderer.sprite = _sprites[0];
            _keyFrame = 1;

            // for every 1/12the time i.e 12fps considering default framerate, jump to next keyframe
            while (_keyFrame < _sprites.Length)
            {
                elapsedTime += Time.deltaTime;

                if (elapsedTime >= targetDeltaTime)
                {
                    _renderer.sprite = _sprites[_keyFrame];
                    _keyFrame++;
                    elapsedTime -= targetDeltaTime;
                }

                if (_loop)
                    _keyFrame %= _sprites.Length;

                yield return null;
            }

            onCompleteAction?.Invoke();
            OnComplete?.Invoke();
        }
    }
}