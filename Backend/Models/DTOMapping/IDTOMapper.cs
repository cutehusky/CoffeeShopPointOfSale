namespace Backend.Models.DTOMapping;

public interface IDTOMapper<TFrom, TTo>
{
    public TTo ConvertTo(TFrom obj);
    
    public TFrom ConvertFrom(TTo obj);

    public void CopyTo(TFrom from, TTo to);
    public void CopyFrom(TFrom from, TTo to);
}