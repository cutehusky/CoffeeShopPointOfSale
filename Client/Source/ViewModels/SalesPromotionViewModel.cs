using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels;

public class SalesPromotionViewModel: ViewModelBase
{
    private Guid _promoId;
    private string _name = "";
    private PromotionType _promotionType = PromotionType.MinCount;
    private float _discountAmount;
    private float _discountPercent;
    private float _minOrderAmount;
    
    // local time
    private DateTimeOffset _validUntil = DateTime.Today.Date.AddDays(1);
    // local time
    private TimeSpan _validUntilTime = TimeSpan.FromHours(23).Add(TimeSpan.FromMinutes(59));
    // local time
    private DateTimeOffset _startDate = DateTime.Today;
    // local time
    private TimeSpan _startTime = TimeSpan.FromHours(0).Add(TimeSpan.FromMinutes(0));
    
    public DateTimeOffset ValidUntilLocalTime => ValidUntil + ValidUntilTime;
    public DateTimeOffset StartDateLocalTime => StartDate + StartTime;

    public Guid PromoId
    {
        get => _promoId;
        set => SetProperty(ref _promoId, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public PromotionType PromotionType
    {
        get => _promotionType;
        set => SetProperty(ref _promotionType, value);
    }

    public float DiscountAmount
    {
        get => _discountAmount;
        set
        {
            if (!float.IsNaN(value))
            {
                if (value < 0)
                    value = 0;
                SetProperty(ref _discountAmount, value);
            }
        }
    }
    
    public float DiscountPercent
    {
        get => _discountPercent;
        set
        {
            if (!float.IsNaN(value))
            {
                if (value < 0)
                    value = 0;
                SetProperty(ref _discountPercent, value);
            }
        }
    }

    public float MinOrderAmount
    {
        get => _minOrderAmount;
        set
        {
            if (!float.IsNaN(value))
            {
                if (value < 0)
                    value = 0;
                SetProperty(ref _minOrderAmount, value);
            }
        }
    }

    public DateTimeOffset StartDate
    {
        get => _startDate;
        set => SetProperty(ref _startDate, value);
    }

    public DateTimeOffset ValidUntil
    {
        get => _validUntil;
        set => SetProperty(ref _validUntil, value);
    }

    public TimeSpan StartTime
    {
        get => _startTime;
        set => SetProperty(ref _startTime, value);
    }

    public TimeSpan ValidUntilTime
    {
        get => _validUntilTime;
        set => SetProperty(ref _validUntilTime, value);
    }
    public ObservableCollection<DetailedOrderViewModel> ProductRequiredInstance { get; set; } = new();
    
    public static SalesPromotionViewModel FromDTO(SalesPromotionDTO salesPromotionDto)
    {
        return new SalesPromotionViewModel()
        {
            PromoId = salesPromotionDto.PromoId,
            Name = salesPromotionDto.Name ?? "",
            PromotionType = salesPromotionDto.PromotionType ?? PromotionType.MinCount,
            DiscountAmount = salesPromotionDto.DiscountAmount ?? 0,
            DiscountPercent = salesPromotionDto.DiscountPercent ?? 0,
            MinOrderAmount = salesPromotionDto.MinOrderAmount ?? 0,
            StartDate = salesPromotionDto.StartDate?.ToLocalTime().Date ?? DateTime.Today,
            ValidUntil = salesPromotionDto.ValidUntil?.ToLocalTime().Date ?? DateTime.MaxValue,
            StartTime = salesPromotionDto.StartDate?.ToLocalTime().TimeOfDay ?? TimeSpan.FromHours(0).Add(TimeSpan.FromMinutes(0)),
            ValidUntilTime = salesPromotionDto.ValidUntil?.ToLocalTime().TimeOfDay ?? TimeSpan.FromHours(23).Add(TimeSpan.FromMinutes(59)),
            ProductRequiredInstance = new ObservableCollection<DetailedOrderViewModel>(salesPromotionDto.ProductRequiredInstance?.Select((tuple => new DetailedOrderViewModel()
            {
                ProductId = tuple.Item1.ProductId,
                Name = tuple.Item1.Name!,
                Price = tuple.Item1.Price ?? 0,
                Quantity = tuple.Item2,
                EstimatedPrepTime = tuple.Item1.EstimatedPrepTime ?? 0,
            })).ToList() ?? []),
        };
    }
    
    public SalesPromotionDTO ToDTO()
    {
        return new SalesPromotionDTO()
        {
            PromoId = PromoId,
            Name = Name,
            PromotionType = PromotionType,
            DiscountAmount = DiscountAmount,
            DiscountPercent = DiscountPercent,
            MinOrderAmount = MinOrderAmount == 0 ? null : MinOrderAmount,
            StartDate = (StartDate.Date + StartTime).ToUniversalTime(),
            ValidUntil = (ValidUntil.Date + ValidUntilTime).ToUniversalTime(),
            ProductRequired = ProductRequiredInstance
                .Where(product => product.ProductId != null)
                .Select((product) => new Tuple<Guid, int>(product.ProductId!.Value,
                product.Quantity)).ToList(),
        };
    }
}