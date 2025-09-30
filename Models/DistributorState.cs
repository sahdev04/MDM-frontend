using MDM.Models;
using System.Collections.Generic;

namespace MDM.Services
{
    public class DistributorState
    {
        public List<Distributor> Distributors { get; private set; } = new();

        public event Action? OnChange;

        public void AddDistributor(Distributor d)
        {
            Distributors.Add(d);
            OnChange?.Invoke();
        }
    }
}
