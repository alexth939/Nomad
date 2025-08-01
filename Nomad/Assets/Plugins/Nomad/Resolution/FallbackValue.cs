namespace Nomad.Resolution
{
    /// <summary>
    /// Represents a value with an optional override and a persistent fallback.
    /// If the main value is set, it will be used; otherwise, the fallback is returned.
    /// </summary>
    /// <typeparam name="T">The type of the stored value.</typeparam>
    public sealed class FallbackValue<T>
    {
        private T _mainValue;
        private T _fallbackValue;
        private bool _isMainValueSet;

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackValue{T}"/> class with a given fallback value.
        /// </summary>
        /// <param name="fallbackValue">The default value to use when no main value is set.</param>
        public FallbackValue(T fallbackValue)
        {
            _fallbackValue = fallbackValue;
            _isMainValueSet = false;
        }

        /// <summary>
        /// Gets a value indicating whether the main value is currently set.
        /// </summary>
        public bool IsMainValueSet => _isMainValueSet;

        /// <summary>
        /// Gets or sets the current value.<br/>
        /// If a main value is set, it is returned; otherwise, the fallback value is used.
        /// Setting this property assigns a new main value.
        /// </summary>
        public T Value
        {
            get => _isMainValueSet ? _mainValue : _fallbackValue;
            set
            {
                _mainValue = value;
                _isMainValueSet = true;
            }
        }

        /// <summary>
        /// Updates the persistent fallback value.
        /// </summary>
        /// <param name="value">The new fallback value.</param>
        public void ChangeFallbackValue(T value) => _fallbackValue = value;

        /// <summary>
        /// Clears the main value if it is set, reverting to fallback.
        /// </summary>
        public void ClearMainValue()
        {
            _mainValue = default;
            _isMainValueSet = false;
        }

        /// <summary>
        /// Gets the current fallback value regardless of whether the main value is set.
        /// </summary>
        /// <returns>The current fallback value.</returns>
        public T GetFallbackValue() => _fallbackValue;

        /// <summary>
        /// Attempts to clear the main value.
        /// </summary>
        /// <returns>
        /// <c>true</c> if the main value was set and has been cleared;
        /// <c>false</c> if the main value was not set.
        /// </returns>
        public bool TryClearMainValue()
        {
            if(_isMainValueSet is false)
                return false;

            _mainValue = default;
            _isMainValueSet = false;

            return true;
        }
    }
}
