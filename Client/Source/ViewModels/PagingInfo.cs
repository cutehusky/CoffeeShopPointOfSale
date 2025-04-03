using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using ABI.System.ComponentModel;

namespace CoffeeShopPointOfSale.ViewModels;

public class PageItem
{
    public string Name { get; set; }
    public int? Number { get; set; }
}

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

    public ObservableCollection<PageItem> PageNumbers { get; } = new();
    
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
    
    public void ForceSetPage(int page)
    {
        _currentPage = page;
        OnPropertyChanged(nameof(CurrentPage));
    }
    
    public void ForceRefresh()
    {
        OnPropertyChanged(nameof(CurrentPage));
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

        int range = _visiblePageCount / 2;

        int start = Math.Max(1, CurrentPage - range);
        int end = Math.Min(TotalPages, CurrentPage + range);

        if (start > 1)
        {
            PageNumbers.Add(new PageItem()
            {
                Name = "1",
                Number = 1
            });
            if (start > 2)
            {
                PageNumbers.Add(new PageItem()
                {
                    Name = "...",
                    Number = null
                });
            }
        }

        for (int i = start; i <= end; i++)
        {
            PageNumbers.Add(new PageItem()
            {
                Name = i.ToString(),
                Number = i
            });
        }

        if (end < TotalPages)
        {
            if (end < TotalPages - 1)
            {
                PageNumbers.Add(new PageItem()
                {
                    Name = "...",
                    Number = null
                });
            }
            PageNumbers.Add(new PageItem()
            {
                Name = TotalPages.ToString(),
                Number = TotalPages
            });
        }
        CanGoNext = CurrentPage < TotalPages;
        CanGoBack = CurrentPage > 1;
    }
}