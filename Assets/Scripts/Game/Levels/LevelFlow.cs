using System;
using Gameson.BalloonPost.App;
using Gameson.BalloonPost.Shared.Levels;

namespace Gameson.BalloonPost.Game.Levels
{
    public enum FlightState { Preparing, Ready, Flying, Delivered }

    public sealed class LevelFlow : IDisposable
    {
        private readonly LevelsService _levels;
        private LevelLayout _layout;
        private PostalBalloon _balloon;

        public event Action StateChanged;
        public event Action LettersChanged;

        public FlightState State { get; private set; }
        public int Number { get; private set; }
        public int Collected { get; private set; }
        public int Total { get; private set; }

        public LevelFlow(LevelsService levels) => _levels = levels;

        internal void Prepare(int number, int total, LevelLayout layout, PostalBalloon balloon)
        {
            Number = number;
            Total = total;
            _layout = layout;
            _balloon = balloon;
            _balloon.LetterCollected += CollectLetter;
            _balloon.Delivered += Finish;
        }

        internal void Ready() => SetState(FlightState.Ready);

        public void Launch()
        {
            if (State != FlightState.Ready)
                return;

            _balloon.Launch(_layout);
            SetState(FlightState.Flying);
        }

        private void CollectLetter()
        {
            Collected++;
            LettersChanged?.Invoke();
        }

        private void Finish()
        {
            if (State != FlightState.Flying)
                return;

            _levels.Complete(Number, Collected);
            SetState(FlightState.Delivered);
        }

        private void SetState(FlightState state)
        {
            State = state;
            StateChanged?.Invoke();
        }

        public void Dispose()
        {
            if (_balloon == null)
                return;

            _balloon.LetterCollected -= CollectLetter;
            _balloon.Delivered -= Finish;
        }
    }
}
