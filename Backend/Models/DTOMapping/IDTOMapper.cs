namespace Backend.Models.DTOMapping;

public interface IDTOMapper<TFrom, TTo>
{
    public TTo ConvertTo(TFrom obj);
    
    public TFrom ConvertFrom(TTo obj);
}