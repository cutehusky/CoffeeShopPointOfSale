using Backend.Models;

namespace Backend.Services.Application;

public class LLMSystemInstruction: ILLMSystemInstruction
{
    private readonly IFileStorage _fileStorage;
    
    public string APIKey { get; private set; }
    
    private string TableStruct { get; set; }
    private string StartPromptSearch { get; set; }
    private string StartPromptChart { get; set; }
    private string ConstraintCommon { get; set; }
    private string ConstraintSearch { get; set; }
    private string ConstraintChart { get; set; }

    
    public string ConstraintBuildChart => String.Format(ConstraintChart, ConstraintCommon);
    
    public string PromptChart => String.Format(StartPromptChart, TableStruct);
    
    public string PromptOrder => String.Format(StartPromptSearch, TableStruct, "Orders");
    public string ConstraintOrder => String.Format(ConstraintSearch, "Orders", "Orders", ConstraintCommon);
    
    public string PromptProduct => String.Format(StartPromptSearch, TableStruct, "Products");
    public string ConstraintProduct => String.Format(ConstraintSearch, "Products", "Products", ConstraintCommon);
    
    public string PromptIngredient => String.Format(StartPromptSearch, TableStruct, "Ingredients");
    public string ConstraintIngredient => String.Format(ConstraintSearch, "Ingredients", "Ingredients", ConstraintCommon);
    
    public string PromptDevice => String.Format(StartPromptSearch, TableStruct, "Devices");
    public string ConstraintDevice => String.Format(ConstraintSearch, "Devices", "Devices", ConstraintCommon);
    
    public string PromptInvoice => String.Format(StartPromptSearch, TableStruct, "Invoices");
    public string ConstraintInvoice => String.Format(ConstraintSearch, "Invoices", "Invoices", ConstraintCommon);
   

    public LLMSystemInstruction(IFileStorage fileStorage)
    {
        _fileStorage = fileStorage;
        Load().Wait();
    }

    public async Task Load()
    {
        APIKey = await _fileStorage.ReadTextFileAsync("Key/GeminiKey.txt");
        TableStruct = await _fileStorage.ReadTextFileAsync("Prompt/DatabaseStruct.sql");
        ConstraintCommon = await _fileStorage.ReadTextFileAsync("Prompt/Constraint_Common.txt");
        StartPromptSearch = await _fileStorage.ReadTextFileAsync("Prompt/StartPrompt_Search.txt");
        ConstraintSearch = await _fileStorage.ReadTextFileAsync("Prompt/Constraint_Search.txt");
        StartPromptChart = await _fileStorage.ReadTextFileAsync("Prompt/StartPrompt_Chart.txt");
        ConstraintChart = await _fileStorage.ReadTextFileAsync("Prompt/Constraint_Chart.txt");
    }
}