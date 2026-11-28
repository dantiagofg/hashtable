//Open Addressing HT
// public override V Get(K key)
// {
//     // probe from HashFunction(key), skipping tombstones,
//     int iInitialHash= HashFunction(key);
//     int iCurrentLocation = iInitialHash;
//     int firstTombstone = -1;
//     int iAttempt= 1;
//     KeyValue<K, V> kv;

//   while (oDataArray[iCurrentLocation] != null )
//   {
//     if (oDataArray[iCurrentLocation].GetType() == typeof(Tombstone))
//     {
//       if (firstTombstone == -1)
//       {
//         firstTombstone = iCurrentLocation;
//       }
//     }
//     kv= (KeyValue<K,V>) oDataArray[iCurrentLocation];
//     if (kv.Key.Equals(key))
//     {
//       // return kv.Value when found,
//       return kv.Value;
//     }
//      iCurrentLocation = (iInitialHash + GetIncrement(iAttempt++, key)) % HTSize;
//   }

//   throw new ApplicationException( "key "+ key+ "not found");

// }

// public int LongestProbeSequence()
// {
//   int maxProbes = 0;
//   foreach (object o in oDataArray)
//   {
//     if (o !=null && o.GetType() == typeof(KeyValue<K, V>))
//     {
//       KeyValue<K,V> kv= (KeyValue<K,V) o;
//       int initial = HashFunction(kv,Key);
//       int current=  initial;
//       int attempt=1;
//       int probes=0;;


//       while (oDataArray[current] !=null)
//       {
//         probes++;
//         if (oDataArray[current].GetType() == typeof(KeyValue<K, V>))
//         {
//           KeyValue<K,V> kvNew = (KeyValue<K,V>) oDataArray[current];
//           if (kvNew.Key.equals(kv.Key))
//           {
//             break;
//           }

//         }
//         current=  (initial + GetIncrement(attempt++, kv.key)) %HTSize;
//       }
//       if (probes > maxProbes)
//       {
//         maxProbes = probes;
//       }
//     }
//   }
//   return maxProbes;
//   }

// ChainingHT 
//   public override V Get(K key)
// {
//    int home = HashFunction(key);      //get the bucket

//    Array_List<KeyValue<K,V>> alCurrent = (Array_List<KeyValue<K,V>>)oDataArray[home]; //cast the bucket

//   if(alCurrent != null)     //if the bucket is not null
//   {
//     //loop through the bucket
//     foreach (KeyValue<K,V> kv in alCurrent)
//     {
//       if (kv.Key.Equals(key))
//       {
//         return kv.Value;

//       }
//     }
//     //we need no increment cause we are already looking in the correct bucket
//   }
//   //the bucket is null, or was not found
//   throw new ApplicationException("Key "+ key+ "not found");
// }

// public int CountTombstones()
// { 
//     int tombstoneCount= 0;


//   for (int i=0; i < HTSize ; i++)
//   {
//     if (oDataArray[i] != null)
//     {
//       if (oDataArray[i].GetType() == Tombstone)
//       {
//         tombstoneCount++;
//       }
//       //else it is a keyvalue so ignore it
//     }    
//   }

//   return tombstoneCount;
// }
