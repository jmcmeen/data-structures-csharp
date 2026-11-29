namespace LabUtils
{
    /// <summary>
    /// A hash table that handles collisions by linear probing: every slot holds at most one
    /// pair, and when a key's slot is taken, it tries the next slot, then the next, until it
    /// finds a free one.
    /// </summary>
    /// <typeparam name="TKey">The type of the keys</typeparam>
    /// <typeparam name="TValue">The type of the values</typeparam>
    public class ProbingHashTable<TKey, TValue> where TKey : notnull
    {
        //probing slows down badly as the table fills, so it grows sooner than a chained table
        private const double MAX_LOAD_FACTOR = 0.5;

        //each slot is empty, holds a pair, or is a "deleted" marker (a tombstone)
        private enum SlotState { Empty, Full, Deleted }

        private TKey[] _keys;
        private TValue[] _values;
        private SlotState[] _states;

        //public auto-implemented properties
        public int Count { get; private set; }

        /// <summary>
        /// How many slots the table has right now
        /// </summary>
        public int Capacity => _keys.Length;

        /// <summary>
        /// The total number of extra slots tried because of collisions, so we can see
        /// how much probing happened
        /// </summary>
        public int Probes { get; private set; }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="capacity">How many slots to start with</param>
        public ProbingHashTable(int capacity = 8)
        {
            capacity = Math.Max(2, capacity);
            _keys = new TKey[capacity];
            _values = new TValue[capacity];
            _states = new SlotState[capacity];
        }

        /// <summary>
        /// Adds a key/value pair, or replaces the value if the key is already there
        /// </summary>
        /// <param name="key">The key</param>
        /// <param name="value">The value</param>
        public void Put(TKey key, TValue value)
        {
            if ((double)(Count + 1) / Capacity > MAX_LOAD_FACTOR)
            {
                Resize(Capacity * 2);
            }

            int index = FindSlot(key, out bool found, out int firstDeleted);

            if (found)
            {
                _values[index] = value;
                return;
            }

            //reuse a deleted slot we passed on the way, if there was one
            if (firstDeleted != -1)
            {
                index = firstDeleted;
            }

            _keys[index] = key;
            _values[index] = value;
            _states[index] = SlotState.Full;
            Count++;
        }

        /// <summary>
        /// Looks up the value for a key
        /// </summary>
        /// <param name="key">The key to look up</param>
        /// <param name="value">The value, if the key was found</param>
        /// <returns>True if the key was found</returns>
        public bool TryGet(TKey key, out TValue value)
        {
            int index = FindSlot(key, out bool found, out _);
            value = found ? _values[index] : default!;
            return found;
        }

        /// <summary>
        /// Removes a key and its value. The slot is marked Deleted rather than Empty: an
        /// empty slot would stop later searches early and hide keys that probed past it.
        /// </summary>
        /// <param name="key">The key to remove</param>
        /// <returns>True if the key was found and removed</returns>
        public bool Remove(TKey key)
        {
            int index = FindSlot(key, out bool found, out _);
            if (!found)
            {
                return false;
            }

            _keys[index] = default!;
            _values[index] = default!;
            _states[index] = SlotState.Deleted;
            Count--;
            return true;
        }

        /// <summary>
        /// Shows what is in each slot: a key, "-" for empty, or "x" for deleted
        /// </summary>
        /// <returns>One entry per slot</returns>
        public string[] Slots()
        {
            string[] slots = new string[Capacity];
            for (int i = 0; i < Capacity; i++)
            {
                slots[i] = _states[i] switch
                {
                    SlotState.Full => $"{_keys[i]}",
                    SlotState.Deleted => "x",
                    _ => "-"
                };
            }

            return slots;
        }

        /// <summary>
        /// Starts at the key's home slot and steps forward (wrapping around) until it finds
        /// the key or an empty slot
        /// </summary>
        /// <param name="key">The key to look for</param>
        /// <param name="found">True if the key is in the table</param>
        /// <param name="firstDeleted">The first deleted slot passed, or -1</param>
        /// <returns>The key's slot if found, otherwise the empty slot where the search stopped</returns>
        private int FindSlot(TKey key, out bool found, out int firstDeleted)
        {
            firstDeleted = -1;
            int index = (key.GetHashCode() & 0x7FFFFFFF) % Capacity;

            for (int step = 0; step < Capacity; step++)
            {
                if (_states[index] == SlotState.Empty)
                {
                    found = false;
                    return index;
                }

                if (_states[index] == SlotState.Full && _keys[index].Equals(key))
                {
                    found = true;
                    return index;
                }

                if (_states[index] == SlotState.Deleted && firstDeleted == -1)
                {
                    firstDeleted = index;
                }

                Probes++;
                index = (index + 1) % Capacity;
            }

            //the table has no empty slots left (only full and deleted ones)
            found = false;
            return firstDeleted;
        }

        /// <summary>
        /// Moves every pair into a bigger table, hashing each key again. Deleted markers
        /// are dropped along the way. O(n)
        /// </summary>
        /// <param name="capacity">How many slots the new table has</param>
        private void Resize(int capacity)
        {
            TKey[] oldKeys = _keys;
            TValue[] oldValues = _values;
            SlotState[] oldStates = _states;

            _keys = new TKey[capacity];
            _values = new TValue[capacity];
            _states = new SlotState[capacity];
            Count = 0;

            for (int i = 0; i < oldKeys.Length; i++)
            {
                if (oldStates[i] == SlotState.Full)
                {
                    Put(oldKeys[i], oldValues[i]);
                }
            }
        }
    }
}
