namespace Backend.Services.Application;

public interface ILLMSystemInstruction
{
    public string APIKey { get;}
    public string PromptChart { get; }
    public string ConstraintBuildChart { get; }
    
    public string PromptOrder { get; }
    public string ConstraintOrder { get; }
    
    public string PromptProduct { get; }
    public string ConstraintProduct { get; }
    
    public string PromptIngredient { get; }
    public string ConstraintIngredient { get; }
    
    public string PromptDevice { get; }
    public string ConstraintDevice { get; }
    
    public string PromptInvoice { get; }
    public string ConstraintInvoice { get; }
}