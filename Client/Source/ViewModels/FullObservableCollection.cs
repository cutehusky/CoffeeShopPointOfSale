using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace CoffeeShopPointOfSale.ViewModels
{
    public sealed class FullObservableCollection<T> : ObservableCollection<T>
        where T : ViewModelBase
    {
        public event NotifyCollectionChangedEventHandler? CollectionItemChanged;

        public FullObservableCollection()
        {
            CollectionChanged += FullObservableCollectionCollectionChanged;
        }

        public FullObservableCollection(IEnumerable<T> pItems) : this()
        {
            foreach (var item in pItems)
            {
                Add(item);
            }
        }

        private void FullObservableCollectionCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
            {
                foreach (var item in e.OldItems)
                {
                    ((INotifyPropertyChanged)item).PropertyChanged -= ItemPropertyChanged;
                }
            }
            if (e.NewItems != null)
            {
                foreach (var item in e.NewItems)
                {
                    ((INotifyPropertyChanged)item).PropertyChanged += ItemPropertyChanged;
                }
            }
        }

        private void ItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var args = new NotifyCollectionChangedEventArgs(
                NotifyCollectionChangedAction.Replace, sender, sender, IndexOf((T)sender!)
            );
            CollectionItemChanged?.Invoke(this, args);
        }
    }
}