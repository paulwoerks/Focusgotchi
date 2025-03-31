using System;
using UnityEngine;

namespace Game.Management.Input
{
    [CreateAssetMenu(menuName = "Data/Input Data")]
    public class InputDataSO : ScriptableObject
    {
        public Action<float> OnZoom;
        public Action<Vector2> OnDrag;
        public Action OnPrimaryUp;
        public bool IsPrimary => TouchCount > 0;
        public bool HasZoom { get; private set; }
        public int TouchCount { get; private set; }
        public Vector2 PrimaryPosition { get; private set; }
        public Vector2 PrimaryDelta { get; private set; }

        public Vector2 SecondaryPosition { get; private set; }
        public Vector2 SecondaryDelta { get; private set; }

        public void SetHasZoom(bool hasZoom) => this.HasZoom = hasZoom;
        public void IncreaseTouchCount(int amount = 1) => TouchCount += amount;
        public void ReduceTouchCount(int amount = 1) => TouchCount -= amount;
        public void SetTouchCount(int touchCount) => TouchCount = touchCount;
        public void SetPrimaryPosition(Vector2 primaryPosition) => PrimaryPosition = primaryPosition;
        public void SetSecondaryPosition(Vector2 secondaryPosition) => SecondaryPosition = secondaryPosition;

        public void SetPrimaryDelta(Vector2 delta) => PrimaryDelta = delta;
        public void SetSecondaryDelta(Vector2 delta) => PrimaryDelta = delta;
    }
}
