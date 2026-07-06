using System.Collections.Generic;
using UnityEngine;
using RedShift.Core;

namespace RedShift.Logistics
{
    [System.Serializable]
    public class CargoEntry
    {
        public ResourceDefinition resource;
        public float amount;
    }

    public class CargoHold : MonoBehaviour
    {
        public float maxCapacity = 50f;
        readonly List<CargoEntry> cargo = new();

        public float CurrentLoad
        {
            get
            {
                float total = 0f;
                foreach (var entry in cargo)
                    total += entry.amount;
                return total;
            }
        }

        public bool TryAdd(ResourceDefinition resource, float amount)
        {
            if (CurrentLoad + amount > maxCapacity) return false;

            var existing = cargo.Find(c => c.resource == resource);
            if (existing != null)
                existing.amount += amount;
            else
                cargo.Add(new CargoEntry { resource = resource, amount = amount });

            return true;
        }

        public void UnloadAll()
        {
            foreach (var entry in cargo)
                Debug.Log($"[Base] Descarregado {entry.amount:F1} de {entry.resource.displayName}");

            cargo.Clear();
        }

        public IReadOnlyList<CargoEntry> GetCargo() => cargo;
    }
}
