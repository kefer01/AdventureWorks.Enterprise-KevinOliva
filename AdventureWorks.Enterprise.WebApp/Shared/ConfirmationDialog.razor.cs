using Microsoft.AspNetCore.Components;

namespace AdventureWorks.Enterprise.WebApp.Shared;

public partial class ConfirmationDialog : ComponentBase
{
    [Parameter] public string Title { get; set; } = "Confirmar";
    [Parameter] public string Message { get; set; } = "¿Está seguro?";
    [Parameter] public EventCallback OnConfirm { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private bool _visible;

    public void Show()=> _visible=true;

    private async Task Confirm(){ _visible=false; if (OnConfirm.HasDelegate) await OnConfirm.InvokeAsync(); }
    private async Task Cancel(){ _visible=false; if (OnCancel.HasDelegate) await OnCancel.InvokeAsync(); }
}
