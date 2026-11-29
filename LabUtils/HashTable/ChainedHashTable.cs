namespace LabUtils
{
    /// <summary>
    /// A hash table that handles collisions by chaining: each bucket holds a small list of
    /// every key/value pair whose key hashes to that bucket.
    /// </summary>
    /// <typeparam name="TKey">The type of the keys</typeparam>
    /// <typeparam name="TValue">The type of the values</typeparam>
    public class ChainedHashTable<TKey, TValue> where TKey : notnull
    {
        //when the average bucket holds more than this many pairs, the table grows
        private const double MAX_LOAD_FACTOR = 0.75;

        private List<KeyValuePair<TKey, TValue>>[] _buckets;

        //public auto-implemented property
        public int Count { get; private set; }

        /// <summary>
        /// How many buckets the table has right now
        /// </summary>
        public int BucketCount => _buckets.Length;

        /// <summary>
        /// The load factor: pairs per bucket. Lower means fewer collisions but more memory
        /// </summary>
        public double LoadFactor => (double)Count / _buckets.Length;

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="bucketCount">How many buckets to start with</param>
        public ChainedHashTable(int bucketCount = 8)
        {
            _buckets = CreateBuckets(Math.Max(1, bucketCount));
        }

        /// <summary>
        /// Works out which bucket a key belongs in. GetHashCode turns the key into an int;
        /// the remainder after dividing by the number of buckets picks one of them.
        /// </summary>
        /// <param name="key">The key</param>
        /// <param name="bucketCount">How many buckets there are; must be at least 1</param>
        /// <returns>The bucket index, from 0 to bucketCount - 1</returns>
        public static int BucketFor(TKey key, int bucketCount)
        {
            if (bucketCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(bucketCount), "There must be at least one bucket.");
            }

            //& 0x7FFFFFFF clears the sign bit, because GetHashCode can be negative
            return (key.GetHashCode() & 0x7FFFFFFF) % bucketCount;
        }

        /// <summary>
        /// Adds a key/value pair, or replaces the value if the key is already there.
        /// O(1) on average: hash to the bucket, then look through its short list
        /// </summary>
        /// <param name="key">The key</param>
        /// <param name="value">The value</param>
        public void Put(TKey key, TValue value)
        {
            List<KeyValuePair<TKey, TValue>> bucket = _buckets[BucketFor(key, _buckets.Length)];

            for (int i = 0; i < bucket.Count; i++)
            {
                if (EqualityComparer<TKey>.Default.Equals(bucket[i].Key, key))
                {
                    bucket[i] = new KeyValuePair<TKey, TValue>(key, value);
                    return;
                }
            }

            bucket.Add(new KeyValuePair<TKey, TValue>(key, value));
            Count++;

            if (LoadFactor > MAX_LOAD_FACTOR)
            {
                Resize(_buckets.Length * 2);
            }
        }

        /// <summary>
        /// Looks up the value for a key. O(1) on average
        /// </summary>
        /// <param name="key">The key to look up</param>
        /// <param name="value">The value, if the key was found</param>
        /// <returns>True if the key was found</returns>
        public bool TryGet(TKey key, out TValue value)
        {
            foreach (KeyValuePair<TKey, TValue> pair in _buckets[BucketFor(key, _buckets.Length)])
            {
                if (EqualityComparer<TKey>.Default.Equals(pair.Key, key))
                {
                    value = pair.Value;
                    return true;
                }
            }

            value = default!;
            return false;
        }

        /// <summary>
        /// Removes a key and its value. O(1) on average
        /// </summary>
        /// <param name="key">The key to remove</param>
        /// <returns>True if the key was found and removed</returns>
        public bool Remove(TKey key)
        {
            List<KeyValuePair<TKey, TValue>> bucket = _buckets[BucketFor(key, _buckets.Length)];

            for (int i = 0; i < bucket.Count; i++)
            {
                if (EqualityComparer<TKey>.Default.Equals(bucket[i].Key, key))
                {
                    bucket.RemoveAt(i);
                    Count--;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Lists how many pairs are in each bucket, to show how evenly the keys spread out
        /// </summary>
        /// <returns>The size of each bucket</returns>
        public int[] BucketSizes()
        {
            return _buckets.Select(b => b.Count).ToArray();
        }

        /// <summary>
        /// Moves every pair into a new, bigger set of buckets. Each key has to be hashed
        /// again, because its bucket depends on how many buckets there are. O(n)
        /// </summary>
        /// <param name="bucketCount">How many buckets the new table has</param>
        private void Resize(int bucketCount)
        {
            List<KeyValuePair<TKey, TValue>>[] old = _buckets;
            _buckets = CreateBuckets(bucketCount);

            foreach (List<KeyValuePair<TKey, TValue>> bucket in old)
            {
                foreach (KeyValuePair<TKey, TValue> pair in bucket)
                {
                    _buckets[BucketFor(pair.Key, bucketCount)].Add(pair);
                }
            }
        }

        /// <summary>
        /// Creates an array of empty buckets
        /// </summary>
        /// <param name="bucketCount">How many buckets to create</param>
        /// <returns>The empty buckets</returns>
        private static List<KeyValuePair<TKey, TValue>>[] CreateBuckets(int bucketCount)
        {
            List<KeyValuePair<TKey, TValue>>[] buckets = new List<KeyValuePair<TKey, TValue>>[bucketCount];
            for (int i = 0; i < bucketCount; i++)
            {
                buckets[i] = new List<KeyValuePair<TKey, TValue>>();
            }

            return buckets;
        }
    }
}
