using System;
using System.Collections.ObjectModel;

namespace CoffeeShopPointOfSale.ViewModels;

public class PagingInfo: ViewModelBase
{
    private bool _canGoNext;
    private bool _canGoBack;
    private int _currentPage;
    private int _totalPages;
    private int _totalItems;
    
    public int TotalItems
    {
        set
        {
            SetProperty(ref _totalItems, value);
            TotalPages = (int) Math.Ceiling((double) value / PageSize);
            if (TotalPages == 0)
                TotalPages = 1;
            CurrentPage = Math.Clamp(CurrentPage, 1, TotalPages);
        }
    }

    public int PageSize
    {
        get => _pageSize;
        set
        {
            SetProperty(ref _pageSize, value);
            TotalPages = (int) Math.Ceiling((double) _totalItems / value);
            if (TotalPages == 0)
                TotalPages = 1;
            CurrentPage = Math.Clamp(CurrentPage, 1, TotalPages);
        }
    }

    private readonly int _visiblePageCount;
    private bool _canGoToLast;
    private bool _canGoToFirst;
    private int _pageSize = 10;

    public PagingInfo(int visiblePageCount = 5)
    {
        if (visiblePageCount <= 0)
            visiblePageCount = 5;
        _visiblePageCount = visiblePageCount % 2 == 0 ? visiblePageCount + 1 : visiblePageCount;
        PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName is nameof(CurrentPage) or nameof(TotalPages))
                UpdatePagingState();
        };
    }

    public ObservableCollection<int> PageNumbers { get; } = new();
    
    public void SetPage(int page)
    {
        if (page <= 0 || page > TotalPages)
            return;
        CurrentPage = page;
    }

    public int TotalPages
    {
        get => _totalPages;
        private set => SetProperty(ref _totalPages, value);
    }

    public int CurrentPage
    {
        get => _currentPage;
        set => SetProperty(ref _currentPage, value);
    }

    public bool CanGoBack
    {
        get => _canGoBack;
        private set => SetProperty(ref _canGoBack, value);
    }

    public bool CanGoNext
    {
        get => _canGoNext;
        private set => SetProperty(ref _canGoNext, value);
    }
    
    public bool CanGoToLast
    {
        private set => SetProperty(ref _canGoToLast, value);
        get => _canGoToLast;
    }

    public bool CanGoToFirst
    {
        get => _canGoToFirst;
        private set => SetProperty(ref _canGoToFirst, value);
    }

    public void GoToNextPage()
    {
        SetPage(CurrentPage + 1);
    }
    
    public void GoToPreviousPage()
    {
        SetPage(CurrentPage - 1);
    }
    
    public void UpdatePagingState()
    {
        PageNumbers.Clear();
        
        var delta = _visiblePageCount / 2 - (TotalPages - CurrentPage);
        if (delta > 0)
            for (int i = CurrentPage - _visiblePageCount / 2 - delta; i < CurrentPage; i++)
            {
                if (i >= 1)
                    PageNumbers.Add(i);
            }
        else
            for (int i = CurrentPage - _visiblePageCount / 2; i < CurrentPage; i++)
            {
                if (i >= 1)
                    PageNumbers.Add(i);
            } 
        
        PageNumbers.Add(CurrentPage);

        delta = _visiblePageCount / 2 - CurrentPage + 1;
        if (delta > 0)
            for (int i = CurrentPage + 1; i <= CurrentPage + _visiblePageCount / 2 + delta;
                 i++)
            {
                if (i <= TotalPages)
                    PageNumbers.Add(i);
            }
        else 
            for (int i = CurrentPage + 1; i <= CurrentPage + _visiblePageCount / 2; i++)
            {
                if (i <= TotalPages)
                    PageNumbers.Add(i);
            }
        
        if (PageNumbers.Count < 5)
        {
            for (int i = 1; i <= TotalPages; i++)
            {
                if (!PageNumbers.Contains(i))
                    PageNumbers.Add(i);
            }
        }
        
        CanGoNext = CurrentPage < TotalPages;
        CanGoBack = CurrentPage > 1;
        CanGoToFirst = CurrentPage > 1;
        CanGoToLast = CurrentPage < TotalPages;
    }
}