using System;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels;

public class VoucherViewModel: ViewModelBase
{
    private Guid _voucherId;
    private string _code = string.Empty;
    private float _discountAmount;
    private float _discountPercent;
    // local time
    private DateTimeOffset _validUntil = DateTime.Today.Date.AddDays(1);
    // local time
    private TimeSpan _validUntilTime = TimeSpan.FromHours(23).Add(TimeSpan.FromMinutes(59));
    // local time
    private DateTimeOffset _startDate = DateTime.Today;
    // local time
    private TimeSpan _startTime = TimeSpan.FromHours(0).Add(TimeSpan.FromMinutes(0));
    
    private int _usedCount;
    private int _maxUseCount;
    private bool _isUnlimited;

    public DateTimeOffset ValidUntilLocalTime => ValidUntil + ValidUntilTime;
    public DateTimeOffset StartDateLocalTime => StartDate + StartTime;
    
    public int RemainingCount => MaxUseCount - UsedCount;

    public bool IsUnlimited
    {
        set => SetProperty(ref _isUnlimited, value);
        get => _isUnlimited;
    }

    public Guid VoucherId
    {
        get => _voucherId;
        set => SetProperty(ref _voucherId, value);
    }

    public string Code
    {
        get => _code;
        set => SetProperty(ref _code, value);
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
                if (value > 100)
                    value = 100;
                SetProperty(ref _discountPercent, value);
            }
        }
    }

    public DateTimeOffset StartDate
    {
        get => _startDate;
        set => SetProperty(ref _startDate, value);
    }

    public TimeSpan StartTime
    {
        get => _startTime;
        set => SetProperty(ref _startTime, value);
    }

    public DateTimeOffset ValidUntil
    {
        get => _validUntil;
        set => SetProperty(ref _validUntil, value);
    }

    public TimeSpan ValidUntilTime
    {
        get => _validUntilTime;
        set => SetProperty(ref _validUntilTime, value);
    }

    public int UsedCount
    {
        get => _usedCount;
        set
        {
            if (value < 0)
                value = 0;
            SetProperty(ref _usedCount, value);
        }
    }

    public int MaxUseCount
    {
        get => _maxUseCount;
        set
        {
            if (value < 1)
                value = 1;
            SetProperty(ref _maxUseCount, value);
        }
    }

    public static VoucherViewModel FromDTO(VoucherDTO dto)
    {
        return new VoucherViewModel
        {
            VoucherId = dto.VoucherId,
            Code = dto.Code!,
            DiscountAmount = dto.DiscountAmount ?? 0,
            DiscountPercent = dto.DiscountPercent ?? 0,
            StartDate = dto.StartDate?.ToLocalTime().Date ?? DateTime.Today,
            ValidUntil = dto.ExpirationDate?.ToLocalTime().Date ?? DateTime.MaxValue,
            StartTime = dto.StartDate?.ToLocalTime().TimeOfDay ?? TimeSpan.FromHours(0).Add(TimeSpan.FromMinutes(0)),
            ValidUntilTime = dto.ExpirationDate?.ToLocalTime().TimeOfDay ?? TimeSpan.FromHours(23).Add(TimeSpan.FromMinutes(59)),
            MaxUseCount = dto.MaxUseCount ?? 1,
            UsedCount = dto.UsedCount ?? 0,
            IsUnlimited = dto.IsUnlimited ?? true
        };
    }
    
    public VoucherDTO ToDTO()
    {
        return new VoucherDTO
        {
            VoucherId = VoucherId,
            Code = Code,
            DiscountAmount = DiscountAmount,
            DiscountPercent = DiscountPercent,
            StartDate = (StartDate.Date + StartTime).ToUniversalTime(),
            ExpirationDate = (ValidUntil.Date + ValidUntilTime).ToUniversalTime(),
            MaxUseCount = MaxUseCount,
            UsedCount = UsedCount,
            IsUnlimited = IsUnlimited
        };
    }
}