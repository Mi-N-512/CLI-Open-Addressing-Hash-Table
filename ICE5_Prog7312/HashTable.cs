using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ICE5_Prog7312
{
    // Custom HashTable implementation using linear probing
    class HashTable
    {
        // Represents a key-value pair in the hash table
        public string Key { get; set; }
        public string Value { get; set; }

        // Constructor to initialise a key-value entry
        public HashTable(string key, string value)
        {
            Key = key;
            Value = value;
        }

        // Internal storage for the hash table with maximum capacity
        private ArrayList table;
        private int capacity; 

        // Constructor to initialise the hash table with a fixed size of 20
        public HashTable(int size = 20)
        {
            capacity = size;
            table = new ArrayList(capacity);

            // Fill the table with null entries initially
            for (int i = 0; i < capacity; i++)
            {
                table.Add(null);
            }
        }

        // Hash function: computes an index for the given key
        private int GetHash(string key)
        {
            return Math.Abs(key.GetHashCode()) % capacity;
        }

        // Add a key-value pair into the table. If key already exists, update its value
        public void Add(string key, string value)
        {
            int index = GetHash(key);
            int startIndex = index; 

            do
            {
                if (table[index] == null || table[index] is string) 
                {
                    // insert new entry
                    table[index] = new HashTable(key, value); 
                    return;
                }
                else if (((HashTable)table[index]).Key == key) 
                {
                    ((HashTable)table[index]).Value = value;
                    return;
                }

                // Linear probing: move to the next index
                index = (index + 1) % capacity;
            } while (index != startIndex); 

            Console.WriteLine("HashTable is full!");
        }

        // Remove an entry with the given key
        // Marks the slot as "DELETED" to allow probing continuity
        public void Remove(string key)
        {
            int index = GetHash(key);
            int startIndex = index;

            do
            {
                if (table[index] == null)
                {
                    // If key not found
                    return; 
                }
                else if (table[index] is HashTable entry && entry.Key == key)
                {
                    table[index] = "DELETED"; 
                    return;
                }

                // Continue probing
                index = (index + 1) % capacity;
            } while (index != startIndex);
        }

        // Check if a given key exists in the table , using boolean values
        public bool Contains(string key)
        {
            int index = GetHash(key);
            int startIndex = index;

            do
            {
                if (table[index] == null)
                {
                    return false; 
                }
                else if (table[index] is HashTable entry && entry.Key == key)
                {
                    return true; 
                }

                // Continue probing
                index = (index + 1) % capacity;
            } while (index != startIndex);

            return false; 
        }

        // Retrieve the value for a given key
        public string Get(string key)
        {
            int index = GetHash(key);
            int startIndex = index;

            do
            {
                if (table[index] == null)
                {
                    return null; 
                }
                else if (table[index] is HashTable entry && entry.Key == key)
                {
                    // return value if key matches
                    return entry.Value; 
                }

                // Continue probing
                index = (index + 1) % capacity;
            } while (index != startIndex);

            return null; 
        }

        // Print all key-value pairs currently in the table
        public void Print()
        {
            Console.WriteLine("HashTable contents:");
            for (int i = 0; i < capacity; i++)
            {
                if (table[i] is HashTable entry)
                {
                    Console.WriteLine($"Index {i}: {entry.Key} => {entry.Value}");
                }
            }
            Console.WriteLine();
        }
    }
}

//https://www.geeksforgeeks.org/dsa/implementing-hash-table-open-addressing-linear-probing-cpp/
// https://www.tutorialsteacher.com/csharp/csharp-hashtable
//https://www.ibm.com/docs/it/i/7.4.0?topic=table-hash-probe
