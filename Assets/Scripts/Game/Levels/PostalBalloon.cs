using System;
using Gameson.BalloonPost.Shared.Levels;
using UnityEngine;
using Zenject;

namespace Gameson.BalloonPost.Game.Levels
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PostalBalloon : MonoBehaviour
    {
        [Inject] private GameConfig _gameConfig;

        private Rigidbody2D _body;
        private Collider2D _destination;
        private bool _arrived;

        public event Action LetterCollected;
        public event Action Delivered;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.simulated = false;
        }

        public void Launch(LevelLayout route)
        {
            _destination = route.DeliveryZone;
            _body.simulated = true;
            _body.linearVelocity = Vector2.up * _gameConfig.AscentSpeed;
        }

        private void FixedUpdate()
        {
            if (!_body.simulated || _arrived)
                return;

            float lift = _gameConfig.LiftForce;
            float verticalDrag = lift / _gameConfig.AscentSpeed;
            float netForce = lift - verticalDrag * _body.linearVelocityY;
            // Integrate drag implicitly so a physics step cannot overshoot the free ascent speed.
            float dampingFactor = 1f + verticalDrag * Time.fixedDeltaTime / _body.mass;
            _body.AddForce(Vector2.up * (netForce / dampingFactor), ForceMode2D.Force);
        }

        public void ApplyForce(Vector2 worldForce)
        {
            if (_body.simulated && !_arrived)
                _body.AddForce(worldForce, ForceMode2D.Force);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == _destination)
            {
                _body.linearVelocity = Vector2.zero;
                _arrived = true;
            }
            else if (other.TryGetComponent(out LetterPickup letter) && letter.TryCollect())
            {
                LetterCollected?.Invoke();
            }
        }

        private void LateUpdate()
        {
            // Let a letter overlapping the destination register in the same physics step.
            if (!_arrived)
                return;

            _arrived = false;
            _body.simulated = false;
            Delivered?.Invoke();
        }
    }
}
