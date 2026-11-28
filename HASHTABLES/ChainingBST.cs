public class ChainingBST<K, V> : A_HashTable<K, V> where K : IComparable<K>
{
    public ChainingBST()
    {
        //start at 5 elements and use default 0.72 load factor
        oDataArray = new object[5];
        iCount = 0;
        dLoadFactorLimit = 0.72;
    }

    public ChainingBST(int iInitialSize, double dLoadFactor)
    {
        //set initial size and custom load factor limit
        oDataArray = new object[iInitialSize];
        iCount = 0;
        this.dLoadFactorLimit = dLoadFactor;
    }

    //Add keyvalue pair to the hashtable
    public override void Add(K key, V vValue)
    {
        //get the bucket index from the hash function
        int iIndex = HashFunction(key);
        //create the keyvalue pair to add
        KeyValue<K, V> KVNew = new KeyValue<K, V>(key, vValue);

        //if this bucket is null, instantiate a new BST here
        if (oDataArray[iIndex] == null)
        {
            oDataArray[iIndex] = new BST<KeyValue<K, V>>();
        }

        //cast the current bucket to a BST holding keyvalue pairs
        BST<KeyValue<K, V>> bstBucket = (BST<KeyValue<K, V>>)oDataArray[iIndex];

        //prevent duplicate keys by looping through every keyvalue pair in the bucket
        foreach (KeyValue<K, V> kv in bstBucket)
        {
            if (kv.CompareTo(KVNew) == 0)
            {
                throw new ApplicationException("Key already exists in the hashtable.");
            }
        }

        //add the keyvalue pair to the bucket
        bstBucket.Add(KVNew);
        //increment count of items
        iCount++;

        //expand if load factor exceeds limit (cast iCount to double so it doesn't do integer division)
        if ((double)iCount / oDataArray.Length > dLoadFactorLimit)
        {
            Expand();
        }
    }

    //Double the table size and rehash all elements
    public void Expand()
    {
        //keep a reference to the old array
        object[] oOldArray = oDataArray;
        //double the size of the table
        oDataArray = new object[oOldArray.Length * 2];
        //reset count to 0 before re-adding
        iCount = 0;

        for (int i = 0; i < oOldArray.Length; i++)
        {
            //if the current bucket in the old table is not null
            if (oOldArray[i] != null)
            {
                //cast the bucket to a BST holding keyvalue pairs
                BST<KeyValue<K, V>> bstBucket = (BST<KeyValue<K, V>>)oOldArray[i];
                //loop through each keyvalue in the bucket and add it to the new table
                foreach (KeyValue<K, V> kv in bstBucket)
                {
                    Add(kv.Key, kv.Value);
                }
            }
        }
    }

    //Remove a key-value pair by key and return removed value
    public override V Remove(K key)
    {
        //get the bucket index for this key
        int iIndex = HashFunction(key);
        //if the current bucket is empty, throw an error
        if (oDataArray[iIndex] == null)
        {
            throw new ApplicationException("Key not found in the hashtable.");
        }

        //cast the current bucket to a BST holding keyvalue pairs
        BST<KeyValue<K, V>> bstBucket = (BST<KeyValue<K, V>>)oDataArray[iIndex];
        //create a dummy keyvalue pair with the key we want to find and remove
        KeyValue<K, V> kvTarget = new KeyValue<K, V>(key, default(V));

        //find retrieves the actual KeyValue node from the BST (or throws an error if not there)
        KeyValue<K, V> kvFound = bstBucket.Find(kvTarget);
        //store the value of the found item so we can return it
        V vRemovedValue = kvFound.Value;

        //remove the item from the bucket
        bstBucket.Remove(kvTarget);
        //decrease count of items
        iCount--;

        //if the bucket is now empty, set it back to null
        if (bstBucket.Count == 0)
        {
            oDataArray[iIndex] = null;
        }

        //return the removed value
        return vRemovedValue;
    }

    //Get value associated to a key
    public override V Get(K key)
    {
        //get the bucket index for this key
        int iIndex = HashFunction(key);
        //if the current bucket is not null
        if (oDataArray[iIndex] != null)
        {
            //cast bucket to a BST holding keyvalue pairs
            BST<KeyValue<K, V>> bstBucket = (BST<KeyValue<K, V>>)oDataArray[iIndex];

            //use the Find method in BST to get the matching entry and return its value
            return bstBucket.Find(new KeyValue<K, V>(key, default(V))).Value;
        }
        //if not found, throw an error
        throw new ApplicationException("Key not found in the hashtable.");
    }

    //GetEnumerator to iterate through all values in the hashtable
    public override IEnumerator<V> GetEnumerator()
    {
        //loop through each bucket in the table
        for (int i = 0; i < oDataArray.Length; i++)
        {
            //if the bucket is not empty
            if (oDataArray[i] != null)
            {
                //cast the bucket to a BST and yield each value
                BST<KeyValue<K, V>> bstBucket = (BST<KeyValue<K, V>>)oDataArray[i];
                foreach (KeyValue<K, V> kv in bstBucket)
                {
                    yield return kv.Value;
                }
            }
        }
    }

    //ToString representation of all key-value pairs in the hashtable
    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        //loop through every bucket and append its keyvalue pairs to the string
        for (int i = 0; i < oDataArray.Length; i++)
        {
            sb.Append("Bucket " + i + ": ");
            if (oDataArray[i] != null)
            {
                BST<KeyValue<K, V>> bstBucket = (BST<KeyValue<K, V>>)oDataArray[i];
                foreach (KeyValue<K, V> kv in bstBucket)
                {
                    sb.Append(kv.ToString() + " ");
                }
            }
            sb.Append("\n");
        }
        return sb.ToString();
    }

    //Required by A_HashTable to compile
    public override ArrayList Keys => throw new NotImplementedException();

    public override void Clear()
    {
        oDataArray = new object[5];
        iCount = 0;
    }
}